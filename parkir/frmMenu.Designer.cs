namespace parkir
{
    partial class frmMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.masterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.memberToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mobilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parkirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.masukToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.keluarParkirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.masterToolStripMenuItem,
            this.parkirToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            //
            // masterToolStripMenuItem
            //
            this.masterToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.memberToolStripMenuItem,
            this.mobilToolStripMenuItem,
            this.toolStripSeparator1,
            this.exitToolStripMenuItem});
            this.masterToolStripMenuItem.Name = "masterToolStripMenuItem";
            this.masterToolStripMenuItem.Size = new System.Drawing.Size(68, 24);
            this.masterToolStripMenuItem.Text = "Master";
            //
            // memberToolStripMenuItem
            //
            this.memberToolStripMenuItem.Name = "memberToolStripMenuItem";
            this.memberToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.memberToolStripMenuItem.Text = "Member";
            this.memberToolStripMenuItem.Click += new System.EventHandler(this.memberToolStripMenuItem_Click);
            //
            // mobilToolStripMenuItem
            //
            this.mobilToolStripMenuItem.Name = "mobilToolStripMenuItem";
            this.mobilToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.mobilToolStripMenuItem.Text = "Mobil";
            this.mobilToolStripMenuItem.Click += new System.EventHandler(this.mobilToolStripMenuItem_Click);
            //
            // toolStripSeparator1
            //
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(221, 6);
            //
            // exitToolStripMenuItem
            //
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.exitToolStripMenuItem.Text = "Keluar";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            //
            // parkirToolStripMenuItem
            //
            this.parkirToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.masukToolStripMenuItem,
            this.keluarParkirToolStripMenuItem});
            this.parkirToolStripMenuItem.Name = "parkirToolStripMenuItem";
            this.parkirToolStripMenuItem.Size = new System.Drawing.Size(60, 24);
            this.parkirToolStripMenuItem.Text = "Parkir";
            //
            // masukToolStripMenuItem
            //
            this.masukToolStripMenuItem.Name = "masukToolStripMenuItem";
            this.masukToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.masukToolStripMenuItem.Text = "Masuk";
            this.masukToolStripMenuItem.Click += new System.EventHandler(this.masukToolStripMenuItem_Click);
            // 
            // keluarParkirToolStripMenuItem
            // 
            this.keluarParkirToolStripMenuItem.Name = "keluarParkirToolStripMenuItem";
            this.keluarParkirToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.keluarParkirToolStripMenuItem.Text = "Keluar";
            this.keluarParkirToolStripMenuItem.Click += new System.EventHandler(this.keluarParkirToolStripMenuItem_Click);
            //
            // frmMenu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMenu";
            this.Text = "Aplikasi Parkir";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem masterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem memberToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mobilToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parkirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem masukToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem keluarParkirToolStripMenuItem;
    }
}
