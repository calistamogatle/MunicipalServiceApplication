using System;
using System.Windows.Forms;
using MunicipalServiceApplication;

namespace MunicipalServiceApplication  
{
    internal static class Program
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
