namespace parkir
{
    partial class FormMobil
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
			this.components = new System.ComponentModel.Container();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.statusStrip1 = new System.Windows.Forms.StatusStrip();
			this.tslPesan = new System.Windows.Forms.ToolStripStatusLabel();
			this.Label3 = new System.Windows.Forms.Label();
			this.btnReload = new System.Windows.Forms.Button();
			this.FlowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
			this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
			this.btnSimpan = new System.Windows.Forms.Button();
			this.btnHapus = new System.Windows.Forms.Button();
			this.btnReset = new System.Windows.Forms.Button();
			this.Label8 = new System.Windows.Forms.Label();
			this.txtNamaMember = new System.Windows.Forms.TextBox();
			this.dgv = new System.Windows.Forms.DataGridView();
			this.Label7 = new System.Windows.Forms.Label();
			this.Label4 = new System.Windows.Forms.Label();
			this.Label1 = new System.Windows.Forms.Label();
			this.lstMemberID = new System.Windows.Forms.ListBox();
			this.txtCatatan = new System.Windows.Forms.TextBox();
			this.FlowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
			this.txtNoPolisi = new System.Windows.Forms.TextBox();
			this.txtMobilID = new System.Windows.Forms.TextBox();
			this.Label2 = new System.Windows.Forms.Label();
			this.statusStrip1.SuspendLayout();
			this.FlowLayoutPanel3.SuspendLayout();
			this.FlowLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
			this.FlowLayoutPanel2.SuspendLayout();
			this.SuspendLayout();
			// 
			// timer1
			// 
			this.timer1.Interval = 3000;
			// 
			// statusStrip1
			// 
			this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
			this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslPesan});
			this.statusStrip1.Location = new System.Drawing.Point(0, 328);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 9, 0);
			this.statusStrip1.Size = new System.Drawing.Size(817, 22);
			this.statusStrip1.TabIndex = 81;
			this.statusStrip1.Text = "statusStrip1";
			// 
			// tslPesan
			// 
			this.tslPesan.Name = "tslPesan";
			this.tslPesan.Size = new System.Drawing.Size(118, 17);
			this.tslPesan.Text = "toolStripStatusLabel1";
			// 
			// Label3
			// 
			this.Label3.AutoSize = true;
			this.Label3.Location = new System.Drawing.Point(483, 248);
			this.Label3.Name = "Label3";
			this.Label3.Size = new System.Drawing.Size(76, 13);
			this.Label3.TabIndex = 80;
			this.Label3.Text = "Nama Member";
			// 
			// btnReload
			// 
			this.btnReload.Location = new System.Drawing.Point(3, 3);
			this.btnReload.Name = "btnReload";
			this.btnReload.Size = new System.Drawing.Size(98, 25);
			this.btnReload.TabIndex = 18;
			this.btnReload.Text = "Reload";
			this.btnReload.UseVisualStyleBackColor = true;
			this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
			// 
			// FlowLayoutPanel3
			// 
			this.FlowLayoutPanel3.Controls.Add(this.btnReload);
			this.FlowLayoutPanel3.Location = new System.Drawing.Point(30, 275);
			this.FlowLayoutPanel3.Name = "FlowLayoutPanel3";
			this.FlowLayoutPanel3.Size = new System.Drawing.Size(424, 34);
			this.FlowLayoutPanel3.TabIndex = 78;
			// 
			// FlowLayoutPanel1
			// 
			this.FlowLayoutPanel1.Controls.Add(this.btnSimpan);
			this.FlowLayoutPanel1.Controls.Add(this.btnHapus);
			this.FlowLayoutPanel1.Controls.Add(this.btnReset);
			this.FlowLayoutPanel1.Location = new System.Drawing.Point(481, 275);
			this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
			this.FlowLayoutPanel1.Size = new System.Drawing.Size(317, 34);
			this.FlowLayoutPanel1.TabIndex = 75;
			// 
			// btnSimpan
			// 
			this.btnSimpan.Location = new System.Drawing.Point(3, 3);
			this.btnSimpan.Name = "btnSimpan";
			this.btnSimpan.Size = new System.Drawing.Size(98, 25);
			this.btnSimpan.TabIndex = 18;
			this.btnSimpan.Text = "Simpan";
			this.btnSimpan.UseVisualStyleBackColor = true;
			this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
			// 
			// btnHapus
			// 
			this.btnHapus.Location = new System.Drawing.Point(107, 3);
			this.btnHapus.Name = "btnHapus";
			this.btnHapus.Size = new System.Drawing.Size(98, 25);
			this.btnHapus.TabIndex = 19;
			this.btnHapus.Text = "Hapus";
			this.btnHapus.UseVisualStyleBackColor = true;
			this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
			// 
			// btnReset
			// 
			this.btnReset.Location = new System.Drawing.Point(211, 3);
			this.btnReset.Name = "btnReset";
			this.btnReset.Size = new System.Drawing.Size(98, 25);
			this.btnReset.TabIndex = 20;
			this.btnReset.Text = "Reset";
			this.btnReset.UseVisualStyleBackColor = true;
			this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
			// 
			// Label8
			// 
			this.Label8.AutoSize = true;
			this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Label8.Location = new System.Drawing.Point(3, 0);
			this.Label8.Name = "Label8";
			this.Label8.Size = new System.Drawing.Size(85, 33);
			this.Label8.TabIndex = 0;
			this.Label8.Text = "Mobil";
			// 
			// txtNamaMember
			// 
			this.txtNamaMember.BackColor = System.Drawing.SystemColors.Window;
			this.txtNamaMember.ReadOnly = true;
			this.txtNamaMember.TabStop = false;
			this.txtNamaMember.Location = new System.Drawing.Point(600, 248);
			this.txtNamaMember.Name = "txtNamaMember";
			this.txtNamaMember.Size = new System.Drawing.Size(190, 20);
			this.txtNamaMember.TabIndex = 79;
			// 
			// dgv
			// 
			this.dgv.AllowUserToAddRows = false;
			this.dgv.AllowUserToDeleteRows = false;
			this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgv.Location = new System.Drawing.Point(30, 56);
			this.dgv.Name = "dgv";
			this.dgv.ReadOnly = true;
			this.dgv.RowHeadersWidth = 62;
			this.dgv.Size = new System.Drawing.Size(424, 213);
			this.dgv.TabIndex = 74;
			this.dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellDoubleClick);
			// 
			// Label7
			// 
			this.Label7.AutoSize = true;
			this.Label7.Location = new System.Drawing.Point(482, 134);
			this.Label7.Name = "Label7";
			this.Label7.Size = new System.Drawing.Size(45, 13);
			this.Label7.TabIndex = 73;
			this.Label7.Text = "Member";
			// 
			// Label4
			// 
			this.Label4.AutoSize = true;
			this.Label4.Location = new System.Drawing.Point(482, 108);
			this.Label4.Name = "Label4";
			this.Label4.Size = new System.Drawing.Size(44, 13);
			this.Label4.TabIndex = 72;
			this.Label4.Text = "Catatan";
			// 
			// Label1
			// 
			this.Label1.AutoSize = true;
			this.Label1.Location = new System.Drawing.Point(482, 56);
			this.Label1.Name = "Label1";
			this.Label1.Size = new System.Drawing.Size(66, 13);
			this.Label1.TabIndex = 70;
			this.Label1.Text = "Nomor Mobil";
			// 
			// lstMemberID
			// 
			this.lstMemberID.FormattingEnabled = true;
			this.lstMemberID.Location = new System.Drawing.Point(600, 134);
			this.lstMemberID.Name = "lstMemberID";
			this.lstMemberID.Size = new System.Drawing.Size(190, 108);
			this.lstMemberID.TabIndex = 69;
			this.lstMemberID.SelectedIndexChanged += new System.EventHandler(this.lstMemberID_SelectedIndexChanged);
			// 
			// txtCatatan
			// 
			this.txtCatatan.Location = new System.Drawing.Point(599, 108);
			this.txtCatatan.Name = "txtCatatan";
			this.txtCatatan.Size = new System.Drawing.Size(190, 20);
			this.txtCatatan.TabIndex = 68;
			// 
			// FlowLayoutPanel2
			// 
			this.FlowLayoutPanel2.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.FlowLayoutPanel2.Controls.Add(this.Label8);
			this.FlowLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
			this.FlowLayoutPanel2.Location = new System.Drawing.Point(0, 0);
			this.FlowLayoutPanel2.Name = "FlowLayoutPanel2";
			this.FlowLayoutPanel2.Size = new System.Drawing.Size(817, 40);
			this.FlowLayoutPanel2.TabIndex = 76;
			// 
			// txtNoPolisi
			// 
			this.txtNoPolisi.Location = new System.Drawing.Point(599, 82);
			this.txtNoPolisi.Name = "txtNoPolisi";
			this.txtNoPolisi.Size = new System.Drawing.Size(190, 20);
			this.txtNoPolisi.TabIndex = 67;
			// 
			// txtMobilID
			// 
			this.txtMobilID.BackColor = System.Drawing.SystemColors.Window;
			this.txtMobilID.ReadOnly = true;
			this.txtMobilID.TabStop = false;
			this.txtMobilID.Location = new System.Drawing.Point(599, 56);
			this.txtMobilID.Name = "txtMobilID";
			this.txtMobilID.Size = new System.Drawing.Size(190, 20);
			this.txtMobilID.TabIndex = 66;
			// 
			// Label2
			// 
			this.Label2.AutoSize = true;
			this.Label2.Location = new System.Drawing.Point(482, 82);
			this.Label2.Name = "Label2";
			this.Label2.Size = new System.Drawing.Size(51, 13);
			this.Label2.TabIndex = 71;
			this.Label2.Text = "No. Polisi";
			// 
			// FormMobil
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(817, 350);
			this.Controls.Add(this.statusStrip1);
			this.Controls.Add(this.Label3);
			this.Controls.Add(this.FlowLayoutPanel3);
			this.Controls.Add(this.FlowLayoutPanel1);
			this.Controls.Add(this.txtNamaMember);
			this.Controls.Add(this.dgv);
			this.Controls.Add(this.Label7);
			this.Controls.Add(this.Label4);
			this.Controls.Add(this.Label1);
			this.Controls.Add(this.lstMemberID);
			this.Controls.Add(this.txtCatatan);
			this.Controls.Add(this.FlowLayoutPanel2);
			this.Controls.Add(this.txtNoPolisi);
			this.Controls.Add(this.txtMobilID);
			this.Controls.Add(this.Label2);
			this.Name = "FormMobil";
			this.Text = "FormMobil";
			this.Load += new System.EventHandler(this.FormMobil_Load);
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			this.FlowLayoutPanel3.ResumeLayout(false);
			this.FlowLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
			this.FlowLayoutPanel2.ResumeLayout(false);
			this.FlowLayoutPanel2.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tslPesan;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Button btnReload;
        internal System.Windows.Forms.FlowLayoutPanel FlowLayoutPanel3;
        internal System.Windows.Forms.FlowLayoutPanel FlowLayoutPanel1;
        internal System.Windows.Forms.Button btnSimpan;
        internal System.Windows.Forms.Button btnHapus;
        internal System.Windows.Forms.Button btnReset;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.TextBox txtNamaMember;
        internal System.Windows.Forms.DataGridView dgv;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.ListBox lstMemberID;
        internal System.Windows.Forms.TextBox txtCatatan;
        internal System.Windows.Forms.FlowLayoutPanel FlowLayoutPanel2;
        internal System.Windows.Forms.TextBox txtNoPolisi;
        internal System.Windows.Forms.TextBox txtMobilID;
        internal System.Windows.Forms.Label Label2;
    }
}