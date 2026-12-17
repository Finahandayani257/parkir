namespace parkir
{
    partial class FormMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.masterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.memberToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.mobilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.keluarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.parkirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.masukToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.keluarToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// menuStrip1
			// 
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.masterToolStripMenuItem,
            this.parkirToolStripMenuItem});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(800, 24);
			this.menuStrip1.TabIndex = 1;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// masterToolStripMenuItem
			// 
			this.masterToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.memberToolStripMenuItem,
            this.mobilToolStripMenuItem,
            this.toolStripSeparator1,
            this.keluarToolStripMenuItem});
			this.masterToolStripMenuItem.Name = "masterToolStripMenuItem";
			this.masterToolStripMenuItem.Size = new System.Drawing.Size(55, 20);
			this.masterToolStripMenuItem.Text = "Master";
			// 
			// memberToolStripMenuItem
			// 
			this.memberToolStripMenuItem.Name = "memberToolStripMenuItem";
			this.memberToolStripMenuItem.Size = new System.Drawing.Size(119, 22);
			this.memberToolStripMenuItem.Text = "Member";
			this.memberToolStripMenuItem.Click += new System.EventHandler(this.memberToolStripMenuItem_Click);
			// 
			// mobilToolStripMenuItem
			// 
			this.mobilToolStripMenuItem.Name = "mobilToolStripMenuItem";
			this.mobilToolStripMenuItem.Size = new System.Drawing.Size(119, 22);
			this.mobilToolStripMenuItem.Text = "Mobil";
			this.mobilToolStripMenuItem.Click += new System.EventHandler(this.mobilToolStripMenuItem_Click);
			// 
			// toolStripSeparator1
			// 
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new System.Drawing.Size(116, 6);
			// 
			// keluarToolStripMenuItem
			// 
			this.keluarToolStripMenuItem.Name = "keluarToolStripMenuItem";
			this.keluarToolStripMenuItem.Size = new System.Drawing.Size(119, 22);
			this.keluarToolStripMenuItem.Text = "Keluar";
			this.keluarToolStripMenuItem.Click += new System.EventHandler(this.keluarToolStripMenuItem_Click);
			// 
			// parkirToolStripMenuItem
			// 
			this.parkirToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.masukToolStripMenuItem,
            this.keluarToolStripMenuItem1});
			this.parkirToolStripMenuItem.Name = "parkirToolStripMenuItem";
			this.parkirToolStripMenuItem.Size = new System.Drawing.Size(49, 20);
			this.parkirToolStripMenuItem.Text = "Parkir";
			// 
			// masukToolStripMenuItem
			// 
			this.masukToolStripMenuItem.Name = "masukToolStripMenuItem";
			this.masukToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
			this.masukToolStripMenuItem.Text = "Masuk";
			this.masukToolStripMenuItem.Click += new System.EventHandler(this.masukToolStripMenuItem_Click);
			// 
			// keluarToolStripMenuItem1
			// 
			this.keluarToolStripMenuItem1.Name = "keluarToolStripMenuItem1";
			this.keluarToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
			this.keluarToolStripMenuItem1.Text = "Keluar";
			this.keluarToolStripMenuItem1.Click += new System.EventHandler(this.keluarToolStripMenuItem1_Click);
			// 
			// FormMenu
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.menuStrip1);
			this.IsMdiContainer = true;
			this.MainMenuStrip = this.menuStrip1;
			this.Name = "FormMenu";
			this.Text = "FormMenu";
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
        private System.Windows.Forms.ToolStripMenuItem keluarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parkirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem masukToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem keluarToolStripMenuItem1;
    }
}