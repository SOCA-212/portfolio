using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace AMOEM
{
    static class Program
    {
        private const uint BCM_SETSHIELD = 0x160C;
        [DllImport("user32", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int SendMessage(IntPtr hWnd, uint Msg, int wParam, IntPtr lParam);
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]

        static void Main(string[] args)
        {
            if (string.IsNullOrEmpty((from o in args where o == "--engage" select o).FirstOrDefault()))
            {
                var btnElevate = new Button();
                btnElevate.FlatStyle = FlatStyle.System;
                SendMessage(btnElevate.Handle, BCM_SETSHIELD, 0, (IntPtr)1);
                var processInfo = new ProcessStartInfo();
                processInfo.Verb = "runas";
                processInfo.FileName = Application.ExecutablePath;
                processInfo.Arguments = string.Join(" ", args.Concat(new[] { "--engage" }).ToArray());
                try
                {
                    Process p = Process.Start(processInfo);
                    p.WaitForExit();
                }
                catch (Win32Exception)
                {
                    //Do nothing. Probably the user cancelled the UAC window or provided invalid credentials.
                }
                Application.Exit();
            }
            else
            {
                // place code that was in the main method here
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new LogInForm());

            }
        }
    }
}
