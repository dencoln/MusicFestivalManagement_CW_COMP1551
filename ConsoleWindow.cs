using System;
using System.Runtime.InteropServices;

namespace MusicFestivalManagement
{
    // open the console when console mode is selected
    internal static class ConsoleWindow
    {
        public static void Open()
        {
            uint inputType = GetFileType(GetStdHandle(-10));
            if (inputType == 3 || inputType == 1)
            {
                return;
            }
            if (!AttachConsole(-1))
            {
                AllocConsole();
            }
        }

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetStdHandle(int handle);
        [DllImport("kernel32.dll")]
        private static extern uint GetFileType(IntPtr handle);
        [DllImport("kernel32.dll")]
        private static extern bool AttachConsole(int processID);
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();
    }
}
