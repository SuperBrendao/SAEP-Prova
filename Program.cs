using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestao
{
    internal static class Program
    {
        
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
           do
            {

                Login login = new Login();

                Form1.voltar = false;

                if (login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new Form1());
                }

            }while (Form1.voltar==true);
        }
    }
}
