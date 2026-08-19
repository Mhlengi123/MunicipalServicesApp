using System;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    /// <summary>
    /// The main entry point for the Municipal Services Application.
    /// </summary>
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainMenuForm());
        }
    }
}
