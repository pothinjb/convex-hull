using System;
using System.Windows.Forms;

namespace ConvexHull.Viewer
{
    internal static class Program
    {
        /// <summary>Entry point of the viewer.</summary>
        [STAThread]
        private static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
