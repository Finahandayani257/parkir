using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static parkir.Program;

namespace parkir
{
    public partial class FormInputBox : Form
    {
        public FormInputBox()
        {
            InitializeComponent();
        }

        private void FormInputBox_Load(object sender, EventArgs e)
        {
			GlobalVar.okInputBox = false;
			lblText.Text = GlobalVar.labelInputBox;
			txtNilaiInputBox.Text = "";
		}

        private void btnCancel_Click(object sender, EventArgs e)
        {
			GlobalVar.nilaiInputBox = "";
			GlobalVar.okInputBox = false;
			this.Close();
		}

        private void btnOK_Click(object sender, EventArgs e)
        {
			GlobalVar.nilaiInputBox = txtNilaiInputBox.Text.Trim();
			GlobalVar.okInputBox = true;
			this.Close();
		}
    }
}
