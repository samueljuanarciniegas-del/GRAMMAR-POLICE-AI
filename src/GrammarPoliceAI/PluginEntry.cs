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
                {
                    File.WriteAllText(settings,
                        "# Pega tu clave de Google AI Studio después del signo igual. No compartas este archivo.\r\n" +
                        "[Gemini]\r\nApiKey=PEGA_AQUI_TU_API\r\n\r\n" +
                        "[Radio]\r\nLanguage=es-ES\r\nPushToTalkKey=RCONTROL\r\nSpeakResponses=true\r\n");
                }

                string key = ReadIniValue(settings, "Gemini", "ApiKey");
                if (!string.IsNullOrWhiteSpace(key) &&
                    !key.Equals("PEGA_AQUI_TU_API", StringComparison.OrdinalIgnoreCase))
                    _gemini = new GeminiClient(key);

                var pr = new PolicingRedefinedAdapter();
                _radio = new VoiceRadio("es-ES", "RCONTROL", _gemini, new CommandRouter(_gemini, pr));
                _radio.Start();
                Game.DisplayNotification(_gemini == null
                    ? "~b~Grammar Police AI~s~ cargado. Falta configurar ApiKey en settings.ini."
                    : "~b~Grammar Police AI~s~ cargado. Mantén CTRL DERECHO para transmitir.");
                Game.LogTrivial("[GrammarPoliceAI] Radio PTT inicializada. Gemini " + (_gemini == null ? "sin configurar" : "configurado") + ". Adaptador PR activado.");
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[GrammarPoliceAI] Error al iniciar: " + ex);
                Game.DisplayNotification("~r~Grammar Police AI~s~: no se pudo iniciar el reconocimiento de voz.");
            }
        }

        private static string ReadIniValue(string path, string section, string key)
        {
            string currentSection = "";
            foreach (string rawLine in File.ReadAllLines(path))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("#")) continue;
                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    currentSection = line.Substring(1, line.Length - 2).Trim();
                    continue;
                }
                if (!currentSection.Equals(section, StringComparison.OrdinalIgnoreCase)) continue;
                int equals = line.IndexOf('=');
                if (equals <= 0) continue;
                if (line.Substring(0, equals).Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
                    return line.Substring(equals + 1).Trim().Trim('"');
            }
            return null;
        }

        public static void Finally()
        {
            if (_radio != null) _radio.Dispose();
            if (_gemini != null) _gemini.Dispose();
            Game.LogTrivial("[GrammarPoliceAI] Plugin detenido.");
        }
    }
}