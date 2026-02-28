using System;
using System.IO;
using System.Windows.Forms;

namespace SportClubStart
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            //папка запуска 
            Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);

            //оформление windows forms
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //запуск формы
            try
            {
                Application.Run(new MainForm());
            }
            catch
            {
            
            }
        }
    }
}
