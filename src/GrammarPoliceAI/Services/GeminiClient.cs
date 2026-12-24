using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using GrammarPoliceAI.Core;

namespace GrammarPoliceAI.Services
{
    public sealed class GeminiClient : IDisposable
    {
        private readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
        private readonly string _apiKey;
        private readonly JavaScriptSerializer _json = new JavaScriptSerializer();

        public GeminiClient(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey)) throw new ArgumentException("Falta la clave de Gemini.", "apiKey");
            _apiKey = apiKey.Trim();
        }

        public async Task<DispatchIntent> InterpretAsync(string transcript)
        {
            string prompt = "Eres despachador policial de roleplay para GTA V LSPDFR. Entiende español natural, variantes colombianas y frases informales. Devuelve exclusivamente JSON válido con intent, unit, code y message. intent solo puede ser STATUS_REQUEST, REQUEST_BACKUP, CANCEL_BACKUP, PLATE_LOOKUP, ACCEPT_CALLOUT o UNKNOWN. Para REQUEST_BACKUP, unit debe ser LocalPatrol, StatePatrol, LocalFemalePatrol, LocalSWAT, LocalK9Patrol, Ambulance, FireDepartment, AnimalControl, Panic, Group, Transport, Tow o FelonyStop. Si pide policía/refuerzos sin especificar usa LocalPatrol. SWAT/GOES=LocalSWAT; K9/perro/canino=LocalK9Patrol; ambulancia/médicos/EMS=Ambulance; bomberos/incendio=FireDepartment; estatal=StatePatrol; grúa=Tow; traslado de detenido=Transport; pánico/emergencia/oficial caído=Panic; grupo de apoyo=Group. code solo Code1, Code2 o Code3; por defecto Code3. CANCEL_BACKUP cuando ordene cancelar o retirar refuerzos. No inventes matrículas ni resultados. Frase: " + transcript;
            var body = new { contents = new[] { new { parts = new[] { new { text = prompt } } } }, generationConfig = new { temperature = 0.1, maxOutputTokens = 180, responseMimeType = "application/json" } };
            string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key=" + Uri.EscapeDataString(_apiKey);
            using (var content = new StringContent(_json.Serialize(body), Encoding.UTF8, "application/json"))
            using (HttpResponseMessage response = await _http.PostAsync(url, content).ConfigureAwait(false))
            {
                string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
                var root = _json.DeserializeObject(responseText) as System.Collections.Generic.Dictionary<string, object>;
                var candidates = root != null && root.ContainsKey("candidates") ? root["candidates"] as object[] : null;
                var candidate = candidates != null && candidates.Length > 0 ? candidates[0] as System.Collections.Generic.Dictionary<string, object> : null;
                var node = candidate != null && candidate.ContainsKey("content") ? candidate["content"] as System.Collections.Generic.Dictionary<string, object> : null;
                var parts = node != null && node.ContainsKey("parts") ? node["parts"] as object[] : null;
                var part = parts != null && parts.Length > 0 ? parts[0] as System.Collections.Generic.Dictionary<string, object> : null;
                string output = part != null && part.ContainsKey("text") ? Convert.ToString(part["text"]) : "";
                if (string.IsNullOrWhiteSpace(output)) return Unknown();
                DispatchIntent parsed = _json.Deserialize<DispatchIntent>(output.Trim());
                return IntentValidator.IsAllowed(parsed) ? parsed : Unknown();
            }
        }

        private static DispatchIntent Unknown() { return new DispatchIntent { Intent = "UNKNOWN" }; }
        public void Dispose() { _http.Dispose(); }
    }
}