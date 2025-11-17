using System;
using System.Windows.Forms;
using RepoDb;

namespace Laboratorio3Inventario
{
    internal static class Program
    {
        /// <summary>
        /// </summary>
        [STAThread]
        static void Main()
        {
            GlobalConfiguration.Setup().UseSqlServer();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}
