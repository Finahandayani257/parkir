namespace parkir
{
    partial class FormParkirMasuk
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
			this.timer2 = new System.Windows.Forms.Timer(this.components);
			this.statusStrip1 = new System.Windows.Forms.StatusStrip();
			this.tslPesan = new System.Windows.Forms.ToolStripStatusLabel();
			this.Timer1 = new System.Windows.Forms.Timer(this.components);
			this.txtTglMasuk = new System.Windows.Forms.TextBox();
			this.FlowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
			this.btnReload = new System.Windows.Forms.Button();
			this.dgv = new System.Windows.Forms.DataGridView();
			this.Label2 = new System.Windows.Forms.Label();
			this.btnSimpan = new System.Windows.Forms.Button();
			this.Label9 = new System.Windows.Forms.Label();
			this.btnHapus = new System.Windows.Forms.Button();
			this.btnReset = new System.Windows.Forms.Button();
			this.txtStrukID = new System.Windows.Forms.TextBox();
			this.Label8 = new System.Windows.Forms.Label();
			this.Label3 = new System.Windows.Forms.Label();
			this.Label1 = new System.Windows.Forms.Label();
			this.txtRateParkir = new System.Windows.Forms.TextBox();
			this.txtNoPolisi = new System.Windows.Forms.TextBox();
			this.txtMemberID = new System.Windows.Forms.TextBox();
			this.txtFeePerJam = new System.Windows.Forms.TextBox();
			this.Label5 = new System.Windows.Forms.Label();
			this.statusStrip1.SuspendLayout();
			this.FlowLayoutPanel3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
			this.SuspendLayout();
			// 
			// timer2
			// 
			this.timer2.Interval = 3000;
			// 
			// statusStrip1
			// 
			this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
			this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslPesan});
			this.statusStrip1.Location = new System.Drawing.Point(0, 285);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 9, 0);
			this.statusStrip1.Size = new System.Drawing.Size(681, 22);
			this.statusStrip1.TabIndex = 84;
			this.statusStrip1.Text = "statusStrip1";
			// 
			// tslPesan
			// 
			this.tslPesan.Name = "tslPesan";
			this.tslPesan.Size = new System.Drawing.Size(118, 17);
			this.tslPesan.Text = "toolStripStatusLabel1";
			// 
			// Timer1
			// 
			this.Timer1.Enabled = true;
			this.Timer1.Interval = 1000;
			this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
			// 
			// txtTglMasuk
			// 
			this.txtTglMasuk.BackColor = System.Drawing.SystemColors.Window;
			this.txtTglMasuk.ReadOnly = true;
			this.txtTglMasuk.TabStop = false;
			this.txtTglMasuk.Location = new System.Drawing.Point(462, 75);
			this.txtTglMasuk.Name = "txtTglMasuk";
			this.txtTglMasuk.Size = new System.Drawing.Size(190, 20);
			this.txtTglMasuk.TabIndex = 82;
			// 
			// FlowLayoutPanel3
			// 
			this.FlowLayoutPanel3.Controls.Add(this.btnReload);
			this.FlowLayoutPanel3.Location = new System.Drawing.Point(22, 231);
			this.FlowLayoutPanel3.Name = "FlowLayoutPanel3";
			this.FlowLayoutPanel3.Size = new System.Drawing.Size(301, 34);
			this.FlowLayoutPanel3.TabIndex = 81;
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
			// dgv
			// 
			this.dgv.AllowUserToAddRows = false;
			this.dgv.AllowUserToDeleteRows = false;
			this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgv.Location = new System.Drawing.Point(22, 12);
			this.dgv.Name = "dgv";
			this.dgv.ReadOnly = true;
			this.dgv.RowHeadersWidth = 62;
			this.dgv.Size = new System.Drawing.Size(301, 213);
			this.dgv.TabIndex = 80;
			this.dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellDoubleClick);
			// 
			// Label2
			// 
			this.Label2.AutoSize = true;
			this.Label2.Location = new System.Drawing.Point(344, 75);
			this.Label2.Name = "Label2";
			this.Label2.Size = new System.Drawing.Size(81, 13);
			this.Label2.TabIndex = 83;
			this.Label2.Text = "Tanggal Masuk";
			// 
			// btnSimpan
			// 
			this.btnSimpan.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSimpan.Location = new System.Drawing.Point(347, 190);
			this.btnSimpan.Name = "btnSimpan";
			this.btnSimpan.Size = new System.Drawing.Size(305, 48);
			this.btnSimpan.TabIndex = 67;
			this.btnSimpan.Text = "Simpan";
			this.btnSimpan.UseVisualStyleBackColor = true;
			this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
			// 
			// Label9
			// 
			this.Label9.AutoSize = true;
			this.Label9.Location = new System.Drawing.Point(344, 49);
			this.Label9.Name = "Label9";
			this.Label9.Size = new System.Drawing.Size(66, 13);
			this.Label9.TabIndex = 79;
			this.Label9.Text = "Nomor Struk";
			// 
			// btnHapus
			// 
			this.btnHapus.Location = new System.Drawing.Point(349, 244);
			this.btnHapus.Name = "btnHapus";
			this.btnHapus.Size = new System.Drawing.Size(145, 25);
			this.btnHapus.TabIndex = 68;
			this.btnHapus.Text = "Hapus";
			this.btnHapus.UseVisualStyleBackColor = true;
			this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
			// 
			// btnReset
			// 
			this.btnReset.Location = new System.Drawing.Point(507, 244);
			this.btnReset.Name = "btnReset";
			this.btnReset.Size = new System.Drawing.Size(145, 25);
			this.btnReset.TabIndex = 69;
			this.btnReset.Text = "Reset";
			this.btnReset.UseVisualStyleBackColor = true;
			this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
			// 
			// txtStrukID
			// 
			this.txtStrukID.BackColor = System.Drawing.SystemColors.Window;
			this.txtStrukID.ReadOnly = true;
			this.txtStrukID.TabStop = false;
			this.txtStrukID.Location = new System.Drawing.Point(462, 49);
			this.txtStrukID.Name = "txtStrukID";
			this.txtStrukID.Size = new System.Drawing.Size(190, 20);
			this.txtStrukID.TabIndex = 78;
			// 
			// Label8
			// 
			this.Label8.AutoSize = true;
			this.Label8.Location = new System.Drawing.Point(344, 154);
			this.Label8.Name = "Label8";
			this.Label8.Size = new System.Drawing.Size(63, 13);
			this.Label8.TabIndex = 77;
			this.Label8.Text = "Fee PerJam";
			// 
			// Label3
			// 
			this.Label3.AutoSize = true;
			this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Label3.Location = new System.Drawing.Point(344, 13);
			this.Label3.Name = "Label3";
			this.Label3.Size = new System.Drawing.Size(97, 25);
			this.Label3.TabIndex = 74;
			this.Label3.Text = "No Polisi";
			// 
			// Label1
			// 
			this.Label1.AutoSize = true;
			this.Label1.Location = new System.Drawing.Point(344, 101);
			this.Label1.Name = "Label1";
			this.Label1.Size = new System.Drawing.Size(79, 13);
			this.Label1.TabIndex = 73;
			this.Label1.Text = "Nomor Member";
			// 
			// txtRateParkir
			// 
			this.txtRateParkir.BackColor = System.Drawing.SystemColors.Window;
			this.txtRateParkir.ReadOnly = true;
			this.txtRateParkir.TabStop = false;
			this.txtRateParkir.Location = new System.Drawing.Point(462, 127);
			this.txtRateParkir.Name = "txtRateParkir";
			this.txtRateParkir.Size = new System.Drawing.Size(190, 20);
			this.txtRateParkir.TabIndex = 72;
			this.txtRateParkir.Text = "0";
			// 
			// txtNoPolisi
			// 
			this.txtNoPolisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtNoPolisi.Location = new System.Drawing.Point(462, 12);
			this.txtNoPolisi.Name = "txtNoPolisi";
			this.txtNoPolisi.Size = new System.Drawing.Size(190, 31);
			this.txtNoPolisi.TabIndex = 71;
			// 
			// txtMemberID
			// 
			this.txtMemberID.BackColor = System.Drawing.SystemColors.Window;
			this.txtMemberID.ReadOnly = true;
			this.txtMemberID.TabStop = false;
			this.txtMemberID.Location = new System.Drawing.Point(462, 101);
			this.txtMemberID.Name = "txtMemberID";
			this.txtMemberID.Size = new System.Drawing.Size(190, 20);
			this.txtMemberID.TabIndex = 70;
			// 
			// txtFeePerJam
			// 
			this.txtFeePerJam.BackColor = System.Drawing.SystemColors.Window;
			this.txtFeePerJam.ReadOnly = true;
			this.txtFeePerJam.TabStop = false;
			this.txtFeePerJam.Location = new System.Drawing.Point(462, 153);
			this.txtFeePerJam.Name = "txtFeePerJam";
			this.txtFeePerJam.Size = new System.Drawing.Size(190, 20);
			this.txtFeePerJam.TabIndex = 76;
			this.txtFeePerJam.Text = "0";
			// 
			// Label5
			// 
			this.Label5.AutoSize = true;
			this.Label5.Location = new System.Drawing.Point(344, 128);
			this.Label5.Name = "Label5";
			this.Label5.Size = new System.Drawing.Size(60, 13);
			this.Label5.TabIndex = 75;
			this.Label5.Text = "Rate Parkir";
			// 
			// FormParkirMasuk
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(681, 307);
			this.Controls.Add(this.statusStrip1);
			this.Controls.Add(this.txtTglMasuk);
			this.Controls.Add(this.FlowLayoutPanel3);
			this.Controls.Add(this.dgv);
			this.Controls.Add(this.Label2);
			this.Controls.Add(this.btnSimpan);
			this.Controls.Add(this.Label9);
			this.Controls.Add(this.btnHapus);
			this.Controls.Add(this.btnReset);
			this.Controls.Add(this.txtStrukID);
			this.Controls.Add(this.Label8);
			this.Controls.Add(this.Label3);
			this.Controls.Add(this.Label1);
			this.Controls.Add(this.txtRateParkir);
			this.Controls.Add(this.txtNoPolisi);
			this.Controls.Add(this.txtMemberID);
			this.Controls.Add(this.txtFeePerJam);
			this.Controls.Add(this.Label5);
			this.Name = "FormParkirMasuk";
			this.Text = "FormParkirMasuk";
			this.Load += new System.EventHandler(this.FormParkirMasuk_Load);
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			this.FlowLayoutPanel3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tslPesan;
        internal System.Windows.Forms.Timer Timer1;
        internal System.Windows.Forms.TextBox txtTglMasuk;
        internal System.Windows.Forms.FlowLayoutPanel FlowLayoutPanel3;
        internal System.Windows.Forms.Button btnReload;
        internal System.Windows.Forms.DataGridView dgv;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Button btnSimpan;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.Button btnHapus;
        internal System.Windows.Forms.Button btnReset;
        internal System.Windows.Forms.TextBox txtStrukID;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.TextBox txtRateParkir;
        internal System.Windows.Forms.TextBox txtNoPolisi;
        internal System.Windows.Forms.TextBox txtMemberID;
        internal System.Windows.Forms.TextBox txtFeePerJam;
        internal System.Windows.Forms.Label Label5;
    }
}