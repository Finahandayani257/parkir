using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace parkir
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            GlobalVar.connString = "server='localhost';user id='root';password=;database='parkir'; " + 
                "uid='root';pwd=; AllowZeroDateTime=true; ConvertZeroDateTime=true";

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMenu());
        }

        public static class GlobalVar
        {
            public static string connString = "";
            public static string psnBG_SimpanOK = "Data berhasil disimpan";

        }
    }
}
