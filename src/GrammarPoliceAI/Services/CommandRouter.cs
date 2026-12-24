using System;
using System.Threading.Tasks;
using GrammarPoliceAI.Core;

namespace GrammarPoliceAI.Services
{
    public sealed class CommandRouter
    {
        private readonly GeminiClient _gemini;
        private readonly PolicingRedefinedAdapter _pr;
        public CommandRouter(GeminiClient gemini, PolicingRedefinedAdapter pr) { _gemini = gemini; _pr = pr; }

        public async Task<string> ProcessAsync(string transcript)
        {
            if (string.IsNullOrWhiteSpace(transcript)) return "";
            string local = transcript.Trim().ToLowerInvariant();
            if (local.Contains("10-4") || local.Contains("afirmativo") || local.Contains("recibido"))
                return "10-4. Copiado, unidad.";
            if (local.Contains("estado") || local.Contains("cómo me encuentro"))
                return "Unidad en servicio. Radio operativa.";
            if (_gemini == null) return "Falta la API de Gemini. Abre Plugins\\GrammarPoliceAI\\settings.ini y pega tu clave en ApiKey.";
            DispatchIntent intent = await _gemini.InterpretAsync(transcript).ConfigureAwait(false);
            if (!IntentValidator.IsAllowed(intent)) return "No pude interpretar la comunicación. Repite el mensaje.";
            switch (intent.Intent.ToUpperInvariant())
            {
                case "STATUS_REQUEST": return "Unidad en servicio. " + (intent.Message ?? "");
                case "REQUEST_BACKUP":
                case "CANCEL_BACKUP": return await _pr.DispatchAsync(intent).ConfigureAwait(false);
                case "PLATE_LOOKUP": return "Consulta de matrícula no está disponible en la API pública de respaldo conectada.";
                case "ACCEPT_CALLOUT": return "La aceptación de callouts requiere una API de callouts independiente.";
                default: return "No entendí el mensaje. Repite la comunicación.";
            }
        }
    }
}