
using System;
using System.Windows.Forms;

namespace SPMS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            ParkingManager.Load();
            Application.Run(new LoginForm());
            ParkingManager.Save();
        }
    }
}
