using System;
using System.IO;
using GrammarPoliceAI.Services;
using Rage;

namespace GrammarPoliceAI
{
    public static class PluginEntry
    {
        private static VoiceRadio _radio;
        private static GeminiClient _gemini;

        public static void Main()
        {
            try
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins", "GrammarPoliceAI");
                Directory.CreateDirectory(folder);
                string settings = Path.Combine(folder, "settings.ini");
                if (!File.Exists(settings))
                    File.WriteAllText(settings, "# Gemini key se lee desde GEMINI_API_KEY\r\nLanguage=es-ES\r\nPushToTalkKey=RCONTROL\r\nSpeakResponses=true\r\n");
                string key = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
                if (!string.IsNullOrWhiteSpace(key)) _gemini = new GeminiClient(key);
                var pr = new PolicingRedefinedAdapter();
                _radio = new VoiceRadio("es-ES", "RCONTROL", _gemini, new CommandRouter(_gemini, pr));
                _radio.Start();
                Game.DisplayNotification("~b~Grammar Police AI~s~ cargado. Mantén CTRL DERECHO para transmitir.");
                Game.LogTrivial("[GrammarPoliceAI] Radio PTT inicializada. Adaptador de Policing Redefined activado.");
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[GrammarPoliceAI] Error al iniciar: " + ex);
                Game.DisplayNotification("~r~Grammar Police AI~s~: no se pudo iniciar el reconocimiento de voz.");
            }
        }

        public static void Finally()
        {
            if (_radio != null) _radio.Dispose();
            if (_gemini != null) _gemini.Dispose();
            Game.LogTrivial("[GrammarPoliceAI] Plugin detenido.");
        }
    }
}