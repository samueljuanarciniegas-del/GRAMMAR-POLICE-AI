using System;
using System.Threading;

namespace Rage
{
    public static class Game
    {
        public static void DisplayNotification(string message) { }
        public static void LogTrivial(string message) { }
    }

    public static class GameFiber
    {
        public static void StartNew(ThreadStart action, string name) { }
        public static void Sleep(int milliseconds) { }
    }
}
