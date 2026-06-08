using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutomotrizRancaño1
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            
            Splash splash = new Splash();
            splash.ShowDialog(); 
            Form1 login = new Form1();
            login.ShowDialog();
            Application.Run();
        }
    }
}
