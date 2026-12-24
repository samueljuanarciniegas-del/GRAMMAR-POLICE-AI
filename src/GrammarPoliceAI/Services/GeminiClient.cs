using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using GrammarPoliceAI.Core;

namespace GrammarPoliceAI.Services
{
    // Interpreta texto ya transcrito. La captura de micrófono/PTT es otro componente.
    public sealed class GeminiClient : IDisposable
    {
        private readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
        private readonly string _apiKey;
        private readonly JavaScriptSerializer _json = new JavaScriptSerializer();

        public GeminiClient(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey)) throw new ArgumentException("Falta la API key de Gemini.", "apiKey");
            _apiKey = apiKey;
        }

        public async Task<DispatchIntent> InterpretAsync(string transcript)
        {
            if (string.IsNullOrWhiteSpace(transcript)) return new DispatchIntent { Intent = "UNKNOWN", Message = "Transcripción vacía." };
            string prompt = "Eres un asistente de despacho policial para un videojuego LSPDFR. Interpreta esta frase y devuelve exclusivamente JSON con intent, unit, code y message. intent debe ser STATUS_REQUEST, REQUEST_BACKUP, CANCEL_BACKUP, PLATE_LOOKUP, ACCEPT_CALLOUT o UNKNOWN. No inventes datos. Frase: " + transcript;
            var body = new { contents = new[] { new { parts = new[] { new { text = prompt } } } }, generationConfig = new { temperature = 0.1, maxOutputTokens = 180 } };
            string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key=" + Uri.EscapeDataString(_apiKey);
            using (var content = new StringContent(_json.Serialize(body), Encoding.UTF8, "application/json"))
            using (HttpResponseMessage response = await _http.PostAsync(url, content).ConfigureAwait(false))
            {
                string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
                var root = _json.DeserializeObject(responseText) as System.Collections.Generic.Dictionary<string, object>;
                if (root == null || !root.ContainsKey("candidates")) return Unknown("Respuesta de Gemini no reconocida.");
                var candidates = root["candidates"] as object[];
                if (candidates == null || candidates.Length == 0) return Unknown("Gemini no devolvió una intención.");
                var candidate = candidates[0] as System.Collections.Generic.Dictionary<string, object>;
                var node = candidate != null && candidate.ContainsKey("content") ? candidate["content"] as System.Collections.Generic.Dictionary<string, object> : null;
                var parts = node != null && node.ContainsKey("parts") ? node["parts"] as object[] : null;
                var part = parts != null && parts.Length > 0 ? parts[0] as System.Collections.Generic.Dictionary<string, object> : null;
                string jsonText = part != null && part.ContainsKey("text") ? Convert.ToString(part["text"]) : null;
                if (string.IsNullOrWhiteSpace(jsonText)) return Unknown("Respuesta vacía de Gemini.");
                jsonText = jsonText.Trim();
                if (jsonText.StartsWith("```", StringComparison.Ordinal))
                {
                    int firstLine = jsonText.IndexOf('\n');
                    int lastFence = jsonText.LastIndexOf("```", StringComparison.Ordinal);
                    if (firstLine >= 0 && lastFence > firstLine) jsonText = jsonText.Substring(firstLine + 1, lastFence - firstLine - 1).Trim();
                }
                DispatchIntent parsed = _json.Deserialize<DispatchIntent>(jsonText);
                return IntentValidator.IsAllowed(parsed) ? parsed : Unknown("Intención rechazada por validación.");
            }
        }

        private static DispatchIntent Unknown(string message) { return new DispatchIntent { Intent = "UNKNOWN", Message = message }; }
        public void Dispose() { _http.Dispose(); }
    }
}
