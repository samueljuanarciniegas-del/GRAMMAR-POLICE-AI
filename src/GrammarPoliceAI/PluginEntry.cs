using Rage;

namespace GrammarPoliceAI
{
    public static class PluginEntry
    {
        public static void Main()
        {
            Game.LogTrivial("[GrammarPoliceAI] Plugin cargado. Proyecto en fase inicial.");
            Game.DisplayNotification("~b~Grammar Police AI~s~: plugin cargado.");
            GameFiber.StartNew(delegate
            {
                while (true) GameFiber.Sleep(1000);
            }, "GrammarPoliceAI.Main");
        }

        public static void Finally()
        {
            Game.LogTrivial("[GrammarPoliceAI] Plugin detenido.");
        }
    }
}
