using System;
using System.Windows.Forms;
using ContainerManager.Forms;

namespace ContainerManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
