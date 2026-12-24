using System;
using System.Threading.Tasks;
using GrammarPoliceAI.Core;

namespace GrammarPoliceAI.Services
{
    public sealed class CommandRouter
    {
        private readonly GeminiClient _gemini;
        public CommandRouter(GeminiClient gemini) { _gemini = gemini; }

        public async Task<string> ProcessAsync(string transcript)
        {
            if (string.IsNullOrWhiteSpace(transcript)) return "";
            string local = transcript.Trim().ToLowerInvariant();
            if (local.Contains("10-4") || local.Contains("afirmativo") || local.Contains("recibido"))
                return "10-4. Copiado, unidad.";
            if (local.Contains("estado") || local.Contains("cómo me encuentro"))
                return "Unidad en servicio. Radio operativa.";
            if (_gemini == null)
                return "Central recibió la transmisión. Gemini no está configurado; los comandos locales siguen activos.";

            DispatchIntent intent = await _gemini.InterpretAsync(transcript).ConfigureAwait(false);
            if (!IntentValidator.IsAllowed(intent)) return "No pude interpretar la comunicación. Repite el mensaje.";
            switch (intent.Intent.ToUpperInvariant())
            {
                case "STATUS_REQUEST": return "Unidad en servicio. " + (intent.Message ?? "");
                case "REQUEST_BACKUP": return "Solicitud de refuerzos identificada. La integración con Policing Redefined todavía no está conectada.";
                case "CANCEL_BACKUP": return "Solicitud de cancelación identificada. Falta conectar el adaptador de refuerzos.";
                case "PLATE_LOOKUP": return "Consulta de matrícula identificada. Falta integrar el sistema de StopThePed.";
                case "ACCEPT_CALLOUT": return "Orden de aceptar servicio identificada. Falta conectar el gestor de callouts.";
                default: return "No entendí el mensaje. Repite la comunicación.";
            }
        }
    }
}