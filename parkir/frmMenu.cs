using System;
using System.Windows.Forms;

namespace parkir
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void BukaForm(Form form)
        {
            form.MdiParent = this;
            form.Show();
        }

        private void memberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BukaForm(new frmMember());
        }

        private void mobilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BukaForm(new Mobil());
        }

        private void masukToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BukaForm(new frmParkirMasuk());
        }

        private void keluarParkirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BukaForm(new frmParkirKeluar());
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
