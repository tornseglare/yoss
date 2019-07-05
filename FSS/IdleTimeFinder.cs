using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.InteropServices;
using System.Diagnostics;

namespace FSS
{
    internal struct LASTINPUTINFO
    {
        public uint cbSize;

        public uint dwTime;
    }

    public class IdleTimeFinder
    {
        // https://docs.microsoft.com/en-us/windows/desktop/api/winuser/nf-winuser-getlastinputinfo
        [DllImport("User32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        // https://msdn.microsoft.com/en-us/library/windows/desktop/ms679360(v=vs.85).aspx
        [DllImport("Kernel32.dll")]
        private static extern uint GetLastError();

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern Int32 GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        // Works, but needs additional tweaking.
        /*public static void AnyForeground()
        {
            IntPtr foreWindow = GetForegroundWindow();

            uint processID;
            GetWindowThreadProcessId(foreWindow, out processID);
            Process proc = Process.GetProcessById((int)processID);

            // "vlc" goes for vlc player. But this is not a very funny solution.
            // TODO: Set processor usage limit in settings. Above that screen saver does not start.
            // TODO: Set list of processes which will stop screen saver from starting if process is foreground window.
            // TODO: processor usage + list of processes checkbox, meaning 
            // "do not start screen saver if any of the processes listed are in the foreground AND the processor usage is above the set limit."
            string name = proc.ProcessName;

            Console.WriteLine(name);
        }*/

        /// <summary>
        /// Get the time since the last input event.
        /// </summary>
        /// <returns></returns>
        public static uint GetIdleTime()
        {
            //AnyForeground();

            uint lastInputTime = IdleTimeFinder.GetLastInputTime();

            return ((uint)Environment.TickCount - lastInputTime);
        }

        /// <summary>
        /// Get the last input time in milliseconds
        /// </summary>
        /// <returns></returns>
        public static uint GetLastInputTime()
        {
            LASTINPUTINFO lastInPut = new LASTINPUTINFO();
            lastInPut.cbSize = (uint)System.Runtime.InteropServices.Marshal.SizeOf(lastInPut);
            if (!GetLastInputInfo(ref lastInPut))
            {
                throw new Exception(GetLastError().ToString());
            }
            return lastInPut.dwTime;
        }
    }
}
