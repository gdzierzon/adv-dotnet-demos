using System;
using System.Windows.Forms;

namespace AsyncAwaitWinForms
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new DashboardForm());
        }
    }
}
