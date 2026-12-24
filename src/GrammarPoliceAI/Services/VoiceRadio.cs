using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Rage;

namespace GrammarPoliceAI.Services
{
    public sealed class VoiceRadio : IDisposable
    {
        [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int key);
        private readonly string _language;
        private readonly int _pttKey;
        private readonly GeminiClient _gemini;
        private readonly CommandRouter _router;
        private SpeechRecognitionEngine _recognizer;
        private SpeechSynthesizer _speaker;
        private volatile bool _running;
        private volatile bool _transmitting;
        private bool _previousKey;

        public VoiceRadio(string language, string keyName, GeminiClient gemini, CommandRouter router)
        {
            _language = language;
            Keys key;
            _pttKey = Enum.TryParse(keyName, true, out key) ? (int)key : (int)Keys.RControlKey;
            _gemini = gemini;
            _router = router;
        }

        public void Start()
        {
            _recognizer = new SpeechRecognitionEngine(new CultureInfo(_language));
            _recognizer.LoadGrammar(new DictationGrammar());
            _recognizer.SetInputToDefaultAudioDevice();
            _recognizer.SpeechRecognized += OnSpeechRecognized;
            _recognizer.RecognizeAsync(RecognizeMode.Multiple);
            _speaker = new SpeechSynthesizer();
            _running = true;
            GameFiber.StartNew(PollKey, "GrammarPoliceAI.PTT");
        }

        private void PollKey()
        {
            while (_running)
            {
                bool down = (GetAsyncKeyState(_pttKey) & 0x8000) != 0;
                if (down && !_previousKey)
                {
                    _transmitting = true;
                    Game.DisplayNotification("~b~RADIO~s~ Transmitiendo...");
                }
                else if (!down && _previousKey)
                {
                    _transmitting = false;
                    Game.DisplayNotification("~b~RADIO~s~ Fin de transmisión.");
                }
                _previousKey = down;
                GameFiber.Sleep(30);
            }
        }

        private void OnSpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (!_transmitting || e.Result == null || e.Result.Confidence < 0.50f) return;
            string transcript = e.Result.Text;
            ThreadPool.QueueUserWorkItem(async delegate
            {
                try
                {
                    string answer = await _router.ProcessAsync(transcript).ConfigureAwait(false);
                    if (string.IsNullOrWhiteSpace(answer)) return;
                    GameFiber.StartNew(delegate
                    {
                        Game.DisplayNotification("~b~CENTRAL:~s~ " + answer);
                        if (_speaker != null) _speaker.SpeakAsync(answer);
                    }, "GrammarPoliceAI.DispatchReply");
                }
                catch (Exception ex) { Game.LogTrivial("[GrammarPoliceAI] Error de voz: " + ex.Message); }
            });
        }

        public void Dispose()
        {
            _running = false;
            _transmitting = false;
            if (_recognizer != null) { _recognizer.SpeechRecognized -= OnSpeechRecognized; _recognizer.Dispose(); _recognizer = null; }
            if (_speaker != null) { _speaker.Dispose(); _speaker = null; }
        }
    }
}