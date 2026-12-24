using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Rage;
using GrammarPoliceAI.Core;

namespace GrammarPoliceAI.Services
{
    // Late-bound PR adapter: no hard reference to PolicingRedefined.dll is needed at build time.
    public sealed class PolicingRedefinedAdapter
    {
        public Task<string> DispatchAsync(DispatchIntent intent)
        {
            var tcs = new TaskCompletionSource<string>();
            GameFiber.StartNew(delegate
            {
                try { tcs.TrySetResult(Dispatch(intent)); }
                catch (Exception ex)
                {
                    Game.LogTrivial("[GrammarPoliceAI] PR API error: " + ex);
                    tcs.TrySetResult("Error al enviar la orden a Policing Redefined. Revisa RagePluginHook.log.");
                }
            }, "GrammarPoliceAI.PRDispatch");
            return tcs.Task;
        }

        private static string Dispatch(DispatchIntent intent)
        {
            Type api = FindType("BackupAPI");
            if (api == null) return "Policing Redefined no está cargado o no se encontró su BackupAPI.";

            string action = (intent.Intent ?? "").ToUpperInvariant();
            if (action == "CANCEL_BACKUP")
            {
                MethodInfo m = api.GetMethod("DismissAllBackupUnits", BindingFlags.Public | BindingFlags.Static);
                if (m == null) return "Tu versión de PR no expone DismissAllBackupUnits.";
                m.Invoke(null, m.GetParameters().Length == 0 ? null : new object[] { false });
                return "Cancelación enviada: se retirarán todas las unidades de apoyo activas.";
            }

            string unit = UnitName(intent.Unit);
            string code = CodeName(intent.Code);
            if (unit == "Panic" || unit == "Group")
            {
                string methodName = unit == "Panic" ? "RequestPanicBackup" : "RequestGroupBackup";
                MethodInfo m = api.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .FirstOrDefault(x => x.Name == methodName && x.GetParameters().Length == (unit == "Panic" ? 2 : 3));
                if (m == null) return "No se encontró " + methodName + " en la API de PR.";
                m.Invoke(null, unit == "Panic" ? new object[] { true, true } : new object[] { true, false, true });
                return unit == "Panic" ? "Alerta de emergencia enviada." : "Grupo de apoyo solicitado.";
            }
            if (unit == "Transport")
            {
                MethodInfo m = api.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .FirstOrDefault(x => x.Name == "RequestPoliceTransport" && x.GetParameters().Length == 4);
                if (m == null) return "No se encontró RequestPoliceTransport en la API de PR.";
                m.Invoke(null, new object[] { ParseEnum(m.GetParameters()[0].ParameterType, code), true, false, true });
                return "Transporte policial solicitado.";
            }
            if (unit == "Tow" || unit == "FelonyStop")
            {
                string methodName = unit == "Tow" ? "RequestTowServiceBackup" : "InitiateFelonyStop";
                MethodInfo m = api.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
                if (m == null) return "No se encontró " + methodName + " en la API de PR.";
                m.Invoke(null, null);
                return unit == "Tow" ? "Abriendo el menú de grúa." : "Iniciando parada de alto riesgo.";
            }

            MethodInfo request = api.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .FirstOrDefault(x => x.Name == "RequestBackup" && x.GetParameters().Length == 5 &&
                    x.GetParameters()[0].ParameterType.IsEnum && x.GetParameters()[1].ParameterType.IsEnum);
            if (request == null) return "No se encontró la firma pública RequestBackup compatible en Policing Redefined.";
            ParameterInfo[] p = request.GetParameters();
            object result = request.Invoke(null, new object[] {
                ParseEnum(p[0].ParameterType, unit), ParseEnum(p[1].ParameterType, code),
                true, false, true
            });
            bool ok = result is bool && (bool)result;
            return ok ? "Refuerzos solicitados a Policing Redefined: " + unit + "." :
                "Policing Redefined rechazó la solicitud de " + unit + ".";
        }

        private static Type FindType(string name)
        {
            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type t = GetTypes(a).FirstOrDefault(x => x != null && x.Name == name);
                if (t != null) return t;
            }
            try
            {
                string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins", "LSPDFR", "PolicingRedefined.dll");
                if (System.IO.File.Exists(path))
                {
                    Assembly a = Assembly.LoadFrom(path);
                    return GetTypes(a).FirstOrDefault(x => x != null && x.Name == name);
                }
            }
            catch (Exception ex) { Game.LogTrivial("[GrammarPoliceAI] PR load: " + ex.Message); }
            return null;
        }

        private static Type[] GetTypes(Assembly a)
        {
            try { return a.GetTypes(); }
            catch (ReflectionTypeLoadException ex) { return ex.Types.Where(x => x != null).ToArray(); }
            catch { return new Type[0]; }
        }

        private static object ParseEnum(Type type, string desired)
        {
            string[] names = Enum.GetNames(type);
            string found = names.FirstOrDefault(x => string.Equals(x, desired, StringComparison.OrdinalIgnoreCase));
            if (found == null && desired.StartsWith("Code", StringComparison.OrdinalIgnoreCase))
                found = names.FirstOrDefault(x => x.IndexOf(desired, StringComparison.OrdinalIgnoreCase) >= 0);
            if (found == null) throw new InvalidOperationException("Valor " + desired + " no existe en " + type.FullName + ". Valores: " + string.Join(", ", names));
            return Enum.Parse(type, found, true);
        }

        private static string CodeName(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "Code3";
            string s = value.ToLowerInvariant();
            if (s.Contains("1") || s.Contains("uno")) return "Code1";
            if (s.Contains("2") || s.Contains("dos")) return "Code2";
            return "Code3";
        }

        private static string UnitName(string value)
        {
            string s = (value ?? "").ToLowerInvariant();
            if (s.Contains("panic") || s.Contains("pánico") || s.Contains("panico") || s.Contains("emergencia") || s.Contains("caído") || s.Contains("caido")) return "Panic";
            if (s.Contains("grupo") || s.Contains("group")) return "Group";
            if (s.Contains("transport") || s.Contains("traslado") || s.Contains("detenido") || s.Contains("preso")) return "Transport";
            if (s.Contains("grúa") || s.Contains("grua") || s.Contains("tow")) return "Tow";
            if (s.Contains("felony") || s.Contains("alto riesgo")) return "FelonyStop";
            if (s.Contains("swat") || s.Contains("noose") || s.Contains("goes")) return "LocalSWAT";
            if (s.Contains("k9") || s.Contains("canino") || s.Contains("perro")) return "LocalK9Patrol";
            if (s.Contains("ambul") || s.Contains("ems") || s.Contains("médic") || s.Contains("medic") || s.Contains("paraméd")) return "Ambulance";
            if (s.Contains("bombero") || s.Contains("fire") || s.Contains("incendio")) return "FireDepartment";
            if (s.Contains("estatal") || s.Contains("state")) return "StatePatrol";
            if (s.Contains("animal")) return "AnimalControl";
            if (s.Contains("mujer") || s.Contains("female")) return "LocalFemalePatrol";
            return "LocalPatrol";
        }
    }
}