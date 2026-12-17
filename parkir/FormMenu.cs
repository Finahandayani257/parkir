using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace parkir
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void memberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMember a = new FormMember();
            a.MdiParent = this;
            a.Show();
        }

        private void mobilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMobil a = new FormMobil();
            a.MdiParent = this;
            a.Show();
        }

        private void masukToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormParkirMasuk a = new FormParkirMasuk();
            a.MdiParent = this;
            a.Show();

        }

        private void keluarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormParkirKeluar a = new FormParkirKeluar();
            a.MdiParent = this;
            a.Show();
        }

        private void keluarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
