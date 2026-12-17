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
            GlobalVar.connString = "server='localhost'; database='parkir'; uid='root'; AllowZeroDateTime=true; ConvertZeroDateTime=true";

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMenu());
        }


        public static class GlobalVar
        {
            public static string connString = "";
            public static string psnBG_SimpanOK = "berhasil...";
            public static string psnST_SimpanOK = "Data berhasil disimpan!";
			public static double rateParkir = 1;            //tuk menghitung tarif parkir, misal 1 = tarif normal, 2 = tarif weekend, 3 = tarif libur nasional
			public static double feePerJam = 2000;          //tuk menghitung tarif parkir per jam, misal 2000 = Rp. 2.000,- per jam
			public static double biayaMenginap = 150000;    //tuk menghitung biaya menginap, misal 150000 = Rp. 150.000,-

			public static double strukHilang = 15000;       //tuk menghitung biaya struk hilang, misal 15000 = Rp. 15.000,-
			public static string pswHapusStruk = "cepatKetik";
			public static string labelInputBox = "";
			public static string nilaiInputBox = "";
			public static bool okInputBox = false;
		}
	}
}
