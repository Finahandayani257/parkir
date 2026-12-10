using System;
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
            GlobalVar.connString = "server='localhost'; database='parkir'; uid='root'; " +
                "AllowZeroDateTime=true; ConvertZeroDateTime=true";

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMenu());
        }

        public static class GlobalVar
        {
            public static string connString = "";
            public static string psnBG_SimpanOK = "Data berhasil disimpan!";
        }
    }
}
