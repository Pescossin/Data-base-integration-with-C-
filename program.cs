using System;
using System.Windows.Forms;

namespace ClienteCRUD
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Views.frmClientes());
        }
    }
}