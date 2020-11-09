using PhanLop.UI;
using System;
using System.Globalization;
using System.Windows.Forms;
using Utils;

namespace PhanLop
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainFRM()); 
        }
    }
}
