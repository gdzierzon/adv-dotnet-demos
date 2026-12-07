using System;
using System.Windows.Forms;

namespace CrossThreadControlsDemo
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MonitorForm());
        }
    }
}
