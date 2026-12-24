using System;
using System.Collections.Generic;

namespace GrammarPoliceAI.Core
{
    public static class IntentValidator
    {
        private static readonly HashSet<string> Allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "STATUS_REQUEST", "REQUEST_BACKUP", "CANCEL_BACKUP", "PLATE_LOOKUP", "ACCEPT_CALLOUT", "UNKNOWN"
        };

        public static bool IsAllowed(DispatchIntent intent)
        {
            return intent != null && !string.IsNullOrWhiteSpace(intent.Intent) && Allowed.Contains(intent.Intent);
        }
    }
}
