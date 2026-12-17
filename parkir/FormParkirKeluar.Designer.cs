namespace parkir
{
    partial class FormParkirKeluar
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
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tslPesan = new System.Windows.Forms.ToolStripStatusLabel();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.FlowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnReload = new System.Windows.Forms.Button();
            this.lblNoStruk = new System.Windows.Forms.Label();
            this.txtStrukID = new System.Windows.Forms.TextBox();
            this.btnLoadUsingStruk = new System.Windows.Forms.Button();
            this.lblNoPolisi = new System.Windows.Forms.Label();
            this.txtNoPolisi = new System.Windows.Forms.TextBox();
            this.btnLoadUsingNoPolisi = new System.Windows.Forms.Button();
            this.Label1 = new System.Windows.Forms.Label();
            this.txtTglMasuk = new System.Windows.Forms.TextBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.txtMemberID = new System.Windows.Forms.TextBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.txtRateParkir = new System.Windows.Forms.TextBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtFeePerJam = new System.Windows.Forms.TextBox();
            this.lblTglKeluar = new System.Windows.Forms.Label();
            this.txtTglKeluar = new System.Windows.Forms.TextBox();
            this.Label5 = new System.Windows.Forms.Label();
            this.txtLamaParkir = new System.Windows.Forms.TextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtBiayaParkir = new System.Windows.Forms.TextBox();
            this.chkStrukHilang = new System.Windows.Forms.CheckBox();
            this.txtStrukHilang = new System.Windows.Forms.TextBox();
            this.Label7 = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.Label8 = new System.Windows.Forms.Label();
            this.txtCash = new System.Windows.Forms.TextBox();
            this.Label9 = new System.Windows.Forms.Label();
            this.txtKembalian = new System.Windows.Forms.TextBox();
            this.btnKeluar = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.Label10 = new System.Windows.Forms.Label();
            this.txtLamaInap = new System.Windows.Forms.TextBox();
            this.Label11 = new System.Windows.Forms.Label();
            this.Label12 = new System.Windows.Forms.Label();
            this.txtBiayaInap = new System.Windows.Forms.TextBox();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.FlowLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            //
            // timer1 (pesan status bar)
            //
            this.timer1.Interval = 3000;
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            //
            // timer2 (jam berjalan Tanggal Keluar)
            //
            this.timer2.Enabled = true;
            this.timer2.Interval = 1000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            //
            // statusStrip1
            //
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslPesan});
            this.statusStrip1.Location = new System.Drawing.Point(0, 398);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1100, 22);
            this.statusStrip1.TabIndex = 40;
            this.statusStrip1.Text = "statusStrip1";
            //
            // tslPesan
            //
            this.tslPesan.Name = "tslPesan";
            this.tslPesan.Size = new System.Drawing.Size(118, 17);
            this.tslPesan.Text = "toolStripStatusLabel1";
            //
            // dgv
            //
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(15, 15);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersWidth = 62;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(400, 290);
            this.dgv.TabIndex = 39;
            this.dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellDoubleClick);
            //
            // FlowLayoutPanel3
            //
            this.FlowLayoutPanel3.Controls.Add(this.btnReload);
            this.FlowLayoutPanel3.Location = new System.Drawing.Point(15, 311);
            this.FlowLayoutPanel3.Name = "FlowLayoutPanel3";
            this.FlowLayoutPanel3.Size = new System.Drawing.Size(400, 34);
            this.FlowLayoutPanel3.TabIndex = 38;
            //
            // btnReload
            //
            this.btnReload.Location = new System.Drawing.Point(3, 3);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(98, 25);
            this.btnReload.TabIndex = 0;
            this.btnReload.Text = "RELOAD";
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            //
            // lblNoStruk
            //
            this.lblNoStruk.AutoSize = true;
            this.lblNoStruk.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblNoStruk.Location = new System.Drawing.Point(430, 17);
            this.lblNoStruk.Name = "lblNoStruk";
            this.lblNoStruk.Size = new System.Drawing.Size(100, 20);
            this.lblNoStruk.TabIndex = 37;
            this.lblNoStruk.Text = "Nomor Struk";
            //
            // txtStrukID
            //
            this.txtStrukID.Location = new System.Drawing.Point(565, 17);
            this.txtStrukID.Name = "txtStrukID";
            this.txtStrukID.Size = new System.Drawing.Size(200, 20);
            this.txtStrukID.TabIndex = 0;
            //
            // btnLoadUsingStruk
            //
            this.btnLoadUsingStruk.Location = new System.Drawing.Point(775, 15);
            this.btnLoadUsingStruk.Name = "btnLoadUsingStruk";
            this.btnLoadUsingStruk.Size = new System.Drawing.Size(55, 25);
            this.btnLoadUsingStruk.TabIndex = 1;
            this.btnLoadUsingStruk.Text = "Load";
            this.btnLoadUsingStruk.UseVisualStyleBackColor = true;
            this.btnLoadUsingStruk.Click += new System.EventHandler(this.btnLoadUsingStruk_Click);
            //
            // lblNoPolisi
            //
            this.lblNoPolisi.AutoSize = true;
            this.lblNoPolisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblNoPolisi.Location = new System.Drawing.Point(430, 52);
            this.lblNoPolisi.Name = "lblNoPolisi";
            this.lblNoPolisi.Size = new System.Drawing.Size(72, 20);
            this.lblNoPolisi.TabIndex = 36;
            this.lblNoPolisi.Text = "No Polisi";
            //
            // txtNoPolisi
            //
            this.txtNoPolisi.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNoPolisi.Location = new System.Drawing.Point(565, 52);
            this.txtNoPolisi.Name = "txtNoPolisi";
            this.txtNoPolisi.Size = new System.Drawing.Size(200, 20);
            this.txtNoPolisi.TabIndex = 2;
            //
            // btnLoadUsingNoPolisi
            //
            this.btnLoadUsingNoPolisi.Location = new System.Drawing.Point(775, 50);
            this.btnLoadUsingNoPolisi.Name = "btnLoadUsingNoPolisi";
            this.btnLoadUsingNoPolisi.Size = new System.Drawing.Size(55, 25);
            this.btnLoadUsingNoPolisi.TabIndex = 3;
            this.btnLoadUsingNoPolisi.Text = "Load";
            this.btnLoadUsingNoPolisi.UseVisualStyleBackColor = true;
            this.btnLoadUsingNoPolisi.Click += new System.EventHandler(this.btnLoadUsingNoPolisi_Click);
            //
            // Label1
            //
            this.Label1.AutoSize = true;
            this.Label1.Location = new System.Drawing.Point(430, 97);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(73, 13);
            this.Label1.TabIndex = 35;
            this.Label1.Text = "Tanggal Masuk";
            //
            // txtTglMasuk
            //
            this.txtTglMasuk.BackColor = System.Drawing.SystemColors.Window;
            this.txtTglMasuk.Location = new System.Drawing.Point(565, 94);
            this.txtTglMasuk.Name = "txtTglMasuk";
            this.txtTglMasuk.ReadOnly = true;
            this.txtTglMasuk.Size = new System.Drawing.Size(200, 20);
            this.txtTglMasuk.TabIndex = 20;
            this.txtTglMasuk.TabStop = false;
            //
            // Label2
            //
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(430, 127);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(76, 13);
            this.Label2.TabIndex = 34;
            this.Label2.Text = "Nomor Member";
            //
            // txtMemberID
            //
            this.txtMemberID.BackColor = System.Drawing.SystemColors.Window;
            this.txtMemberID.Location = new System.Drawing.Point(565, 124);
            this.txtMemberID.Name = "txtMemberID";
            this.txtMemberID.ReadOnly = true;
            this.txtMemberID.Size = new System.Drawing.Size(200, 20);
            this.txtMemberID.TabIndex = 21;
            this.txtMemberID.TabStop = false;
            //
            // Label3
            //
            this.Label3.AutoSize = true;
            this.Label3.Location = new System.Drawing.Point(430, 157);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(60, 13);
            this.Label3.TabIndex = 33;
            this.Label3.Text = "Rate Parkir";
            //
            // txtRateParkir
            //
            this.txtRateParkir.BackColor = System.Drawing.SystemColors.Window;
            this.txtRateParkir.Location = new System.Drawing.Point(565, 154);
            this.txtRateParkir.Name = "txtRateParkir";
            this.txtRateParkir.ReadOnly = true;
            this.txtRateParkir.Size = new System.Drawing.Size(200, 20);
            this.txtRateParkir.TabIndex = 22;
            this.txtRateParkir.TabStop = false;
            this.txtRateParkir.Text = "0";
            this.txtRateParkir.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // Label4
            //
            this.Label4.AutoSize = true;
            this.Label4.Location = new System.Drawing.Point(430, 187);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(55, 13);
            this.Label4.TabIndex = 32;
            this.Label4.Text = "Fee PerJam";
            //
            // txtFeePerJam
            //
            this.txtFeePerJam.BackColor = System.Drawing.SystemColors.Window;
            this.txtFeePerJam.Location = new System.Drawing.Point(565, 184);
            this.txtFeePerJam.Name = "txtFeePerJam";
            this.txtFeePerJam.ReadOnly = true;
            this.txtFeePerJam.Size = new System.Drawing.Size(200, 20);
            this.txtFeePerJam.TabIndex = 23;
            this.txtFeePerJam.TabStop = false;
            this.txtFeePerJam.Text = "0";
            this.txtFeePerJam.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblTglKeluar
            //
            this.lblTglKeluar.AutoSize = true;
            this.lblTglKeluar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblTglKeluar.Location = new System.Drawing.Point(430, 224);
            this.lblTglKeluar.Name = "lblTglKeluar";
            this.lblTglKeluar.Size = new System.Drawing.Size(105, 20);
            this.lblTglKeluar.TabIndex = 31;
            this.lblTglKeluar.Text = "Tanggal Keluar";
            //
            // txtTglKeluar
            //
            this.txtTglKeluar.BackColor = System.Drawing.SystemColors.Window;
            this.txtTglKeluar.Location = new System.Drawing.Point(565, 224);
            this.txtTglKeluar.Name = "txtTglKeluar";
            this.txtTglKeluar.ReadOnly = true;
            this.txtTglKeluar.Size = new System.Drawing.Size(200, 20);
            this.txtTglKeluar.TabIndex = 24;
            this.txtTglKeluar.TabStop = false;
            //
            // Label5
            //
            this.Label5.AutoSize = true;
            this.Label5.Location = new System.Drawing.Point(430, 259);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(88, 13);
            this.Label5.TabIndex = 30;
            this.Label5.Text = "Lama Parkir (Jam)";
            //
            // txtLamaParkir
            //
            this.txtLamaParkir.BackColor = System.Drawing.SystemColors.Window;
            this.txtLamaParkir.Location = new System.Drawing.Point(565, 256);
            this.txtLamaParkir.Name = "txtLamaParkir";
            this.txtLamaParkir.ReadOnly = true;
            this.txtLamaParkir.Size = new System.Drawing.Size(200, 20);
            this.txtLamaParkir.TabIndex = 25;
            this.txtLamaParkir.TabStop = false;
            this.txtLamaParkir.Text = "0";
            this.txtLamaParkir.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // Label6
            //
            this.Label6.AutoSize = true;
            this.Label6.Location = new System.Drawing.Point(430, 289);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(60, 13);
            this.Label6.TabIndex = 29;
            this.Label6.Text = "Biaya Parkir";
            //
            // txtBiayaParkir
            //
            this.txtBiayaParkir.BackColor = System.Drawing.SystemColors.Window;
            this.txtBiayaParkir.Location = new System.Drawing.Point(565, 286);
            this.txtBiayaParkir.Name = "txtBiayaParkir";
            this.txtBiayaParkir.ReadOnly = true;
            this.txtBiayaParkir.Size = new System.Drawing.Size(200, 20);
            this.txtBiayaParkir.TabIndex = 26;
            this.txtBiayaParkir.TabStop = false;
            this.txtBiayaParkir.Text = "0";
            this.txtBiayaParkir.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // chkStrukHilang
            //
            this.chkStrukHilang.AutoSize = true;
            this.chkStrukHilang.Location = new System.Drawing.Point(433, 318);
            this.chkStrukHilang.Name = "chkStrukHilang";
            this.chkStrukHilang.Size = new System.Drawing.Size(78, 17);
            this.chkStrukHilang.TabIndex = 4;
            this.chkStrukHilang.Text = "Struk hilang";
            this.chkStrukHilang.UseVisualStyleBackColor = true;
            this.chkStrukHilang.CheckedChanged += new System.EventHandler(this.chkStrukHilang_CheckedChanged);
            //
            // txtStrukHilang
            //
            this.txtStrukHilang.BackColor = System.Drawing.SystemColors.Window;
            this.txtStrukHilang.Location = new System.Drawing.Point(565, 316);
            this.txtStrukHilang.Name = "txtStrukHilang";
            this.txtStrukHilang.ReadOnly = true;
            this.txtStrukHilang.Size = new System.Drawing.Size(200, 20);
            this.txtStrukHilang.TabIndex = 27;
            this.txtStrukHilang.TabStop = false;
            this.txtStrukHilang.Text = "0";
            this.txtStrukHilang.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // Label7
            //
            this.Label7.AutoSize = true;
            this.Label7.Location = new System.Drawing.Point(850, 20);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(93, 13);
            this.Label7.TabIndex = 28;
            this.Label7.Text = "Total Biaya Parkir";
            //
            // txtTotal
            //
            this.txtTotal.BackColor = System.Drawing.SystemColors.Window;
            this.txtTotal.Location = new System.Drawing.Point(960, 17);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(125, 20);
            this.txtTotal.TabIndex = 28;
            this.txtTotal.TabStop = false;
            this.txtTotal.Text = "0";
            this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // Label8
            //
            this.Label8.AutoSize = true;
            this.Label8.Location = new System.Drawing.Point(850, 50);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(29, 13);
            this.Label8.TabIndex = 27;
            this.Label8.Text = "Cash";
            //
            // txtCash
            //
            this.txtCash.Location = new System.Drawing.Point(960, 47);
            this.txtCash.Name = "txtCash";
            this.txtCash.Size = new System.Drawing.Size(125, 20);
            this.txtCash.TabIndex = 5;
            this.txtCash.Text = "0";
            this.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCash.TextChanged += new System.EventHandler(this.txtCash_TextChanged);
            this.txtCash.DoubleClick += new System.EventHandler(this.txtCash_DoubleClick);
            //
            // Label9
            //
            this.Label9.AutoSize = true;
            this.Label9.Location = new System.Drawing.Point(850, 80);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(52, 13);
            this.Label9.TabIndex = 26;
            this.Label9.Text = "Kembalian";
            //
            // txtKembalian
            //
            this.txtKembalian.BackColor = System.Drawing.SystemColors.Window;
            this.txtKembalian.Location = new System.Drawing.Point(960, 77);
            this.txtKembalian.Name = "txtKembalian";
            this.txtKembalian.ReadOnly = true;
            this.txtKembalian.Size = new System.Drawing.Size(125, 20);
            this.txtKembalian.TabIndex = 29;
            this.txtKembalian.TabStop = false;
            this.txtKembalian.Text = "0";
            this.txtKembalian.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // btnKeluar
            //
            this.btnKeluar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnKeluar.Location = new System.Drawing.Point(850, 115);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(235, 50);
            this.btnKeluar.TabIndex = 6;
            this.btnKeluar.Text = "Keluar Parkir";
            this.btnKeluar.UseVisualStyleBackColor = true;
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);
            //
            // btnReset
            //
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnReset.Location = new System.Drawing.Point(850, 172);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(235, 40);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "RESET";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            //
            // Label10
            //
            this.Label10.AutoSize = true;
            this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Label10.Location = new System.Drawing.Point(850, 236);
            this.Label10.Name = "Label10";
            this.Label10.Size = new System.Drawing.Size(55, 20);
            this.Label10.TabIndex = 25;
            this.Label10.Text = "Nginap";
            //
            // txtLamaInap
            //
            this.txtLamaInap.BackColor = System.Drawing.SystemColors.Window;
            this.txtLamaInap.Location = new System.Drawing.Point(960, 236);
            this.txtLamaInap.Name = "txtLamaInap";
            this.txtLamaInap.ReadOnly = true;
            this.txtLamaInap.Size = new System.Drawing.Size(60, 20);
            this.txtLamaInap.TabIndex = 30;
            this.txtLamaInap.TabStop = false;
            this.txtLamaInap.Text = "0";
            this.txtLamaInap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // Label11
            //
            this.Label11.AutoSize = true;
            this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Label11.Location = new System.Drawing.Point(1028, 237);
            this.Label11.Name = "Label11";
            this.Label11.Size = new System.Drawing.Size(34, 17);
            this.Label11.TabIndex = 24;
            this.Label11.Text = "Hari";
            //
            // Label12
            //
            this.Label12.AutoSize = true;
            this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Label12.Location = new System.Drawing.Point(850, 292);
            this.Label12.Name = "Label12";
            this.Label12.Size = new System.Drawing.Size(98, 20);
            this.Label12.TabIndex = 23;
            this.Label12.Text = "Biaya nginap";
            //
            // txtBiayaInap
            //
            this.txtBiayaInap.BackColor = System.Drawing.SystemColors.Window;
            this.txtBiayaInap.Location = new System.Drawing.Point(960, 294);
            this.txtBiayaInap.Name = "txtBiayaInap";
            this.txtBiayaInap.ReadOnly = true;
            this.txtBiayaInap.Size = new System.Drawing.Size(125, 20);
            this.txtBiayaInap.TabIndex = 31;
            this.txtBiayaInap.TabStop = false;
            this.txtBiayaInap.Text = "0";
            this.txtBiayaInap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // FormParkirKeluar
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 420);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.FlowLayoutPanel3);
            this.Controls.Add(this.lblNoStruk);
            this.Controls.Add(this.txtStrukID);
            this.Controls.Add(this.btnLoadUsingStruk);
            this.Controls.Add(this.lblNoPolisi);
            this.Controls.Add(this.txtNoPolisi);
            this.Controls.Add(this.btnLoadUsingNoPolisi);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.txtTglMasuk);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.txtMemberID);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.txtRateParkir);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.txtFeePerJam);
            this.Controls.Add(this.lblTglKeluar);
            this.Controls.Add(this.txtTglKeluar);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.txtLamaParkir);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.txtBiayaParkir);
            this.Controls.Add(this.chkStrukHilang);
            this.Controls.Add(this.txtStrukHilang);
            this.Controls.Add(this.Label7);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.Label8);
            this.Controls.Add(this.txtCash);
            this.Controls.Add(this.Label9);
            this.Controls.Add(this.txtKembalian);
            this.Controls.Add(this.btnKeluar);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.Label10);
            this.Controls.Add(this.txtLamaInap);
            this.Controls.Add(this.Label11);
            this.Controls.Add(this.Label12);
            this.Controls.Add(this.txtBiayaInap);
            this.Name = "FormParkirKeluar";
            this.Text = "Parkir - KELUAR";
            this.Load += new System.EventHandler(this.FormParkirKeluar_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.FlowLayoutPanel3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        internal System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tslPesan;
        internal System.Windows.Forms.DataGridView dgv;
        internal System.Windows.Forms.FlowLayoutPanel FlowLayoutPanel3;
        internal System.Windows.Forms.Button btnReload;
        internal System.Windows.Forms.Label lblNoStruk;
        internal System.Windows.Forms.TextBox txtStrukID;
        internal System.Windows.Forms.Button btnLoadUsingStruk;
        internal System.Windows.Forms.Label lblNoPolisi;
        internal System.Windows.Forms.TextBox txtNoPolisi;
        internal System.Windows.Forms.Button btnLoadUsingNoPolisi;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.TextBox txtTglMasuk;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.TextBox txtMemberID;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.TextBox txtRateParkir;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.TextBox txtFeePerJam;
        internal System.Windows.Forms.Label lblTglKeluar;
        internal System.Windows.Forms.TextBox txtTglKeluar;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.TextBox txtLamaParkir;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.TextBox txtBiayaParkir;
        internal System.Windows.Forms.CheckBox chkStrukHilang;
        internal System.Windows.Forms.TextBox txtStrukHilang;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.TextBox txtTotal;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.TextBox txtCash;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.TextBox txtKembalian;
        internal System.Windows.Forms.Button btnKeluar;
        internal System.Windows.Forms.Button btnReset;
        internal System.Windows.Forms.Label Label10;
        internal System.Windows.Forms.TextBox txtLamaInap;
        internal System.Windows.Forms.Label Label11;
        internal System.Windows.Forms.Label Label12;
        internal System.Windows.Forms.TextBox txtBiayaInap;
    }
}
