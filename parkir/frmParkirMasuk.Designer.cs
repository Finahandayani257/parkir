namespace parkir
{
    partial class frmParkirMasuk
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
            this.lblNoPolisi = new System.Windows.Forms.Label();
            this.cboNoPolisi = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.txtNoStruk = new System.Windows.Forms.TextBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.dtpTglMasuk = new System.Windows.Forms.DateTimePicker();
            this.Label3 = new System.Windows.Forms.Label();
            this.txtMemberID = new System.Windows.Forms.TextBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtRateParkir = new System.Windows.Forms.TextBox();
            this.Label5 = new System.Windows.Forms.Label();
            this.txtFeePerJam = new System.Windows.Forms.TextBox();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.FlowLayoutPanel3.SuspendLayout();
            this.FlowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            //
            // timer1
            //
            this.timer1.Interval = 3000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // timer2 (jam berjalan untuk Tanggal Masuk)
            //
            this.timer2.Interval = 1000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            //
            // statusStrip1
            //
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslPesan});
            this.statusStrip1.Location = new System.Drawing.Point(0, 358);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(817, 22);
            this.statusStrip1.TabIndex = 20;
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
            this.dgv.Location = new System.Drawing.Point(20, 20);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersWidth = 62;
            this.dgv.Size = new System.Drawing.Size(400, 280);
            this.dgv.TabIndex = 19;
            this.dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellDoubleClick);
            //
            // FlowLayoutPanel3
            //
            this.FlowLayoutPanel3.Controls.Add(this.btnReload);
            this.FlowLayoutPanel3.Location = new System.Drawing.Point(20, 306);
            this.FlowLayoutPanel3.Name = "FlowLayoutPanel3";
            this.FlowLayoutPanel3.Size = new System.Drawing.Size(400, 34);
            this.FlowLayoutPanel3.TabIndex = 18;
            //
            // btnReload
            //
            this.btnReload.Location = new System.Drawing.Point(3, 3);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(98, 25);
            this.btnReload.TabIndex = 0;
            this.btnReload.Text = "Reload";
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            //
            // lblNoPolisi
            //
            this.lblNoPolisi.AutoSize = true;
            this.lblNoPolisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.lblNoPolisi.Location = new System.Drawing.Point(445, 20);
            this.lblNoPolisi.Name = "lblNoPolisi";
            this.lblNoPolisi.Size = new System.Drawing.Size(101, 25);
            this.lblNoPolisi.TabIndex = 17;
            this.lblNoPolisi.Text = "No Polisi";
            //
            // cboNoPolisi
            //
            this.cboNoPolisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cboNoPolisi.FormattingEnabled = true;
            this.cboNoPolisi.Location = new System.Drawing.Point(590, 20);
            this.cboNoPolisi.Name = "cboNoPolisi";
            this.cboNoPolisi.Size = new System.Drawing.Size(200, 28);
            this.cboNoPolisi.TabIndex = 0;
            this.cboNoPolisi.SelectedIndexChanged += new System.EventHandler(this.cboNoPolisi_SelectedIndexChanged);
            //
            // Label1
            //
            this.Label1.AutoSize = true;
            this.Label1.Location = new System.Drawing.Point(447, 68);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(66, 13);
            this.Label1.TabIndex = 16;
            this.Label1.Text = "Nomor Struk";
            //
            // txtNoStruk
            //
            this.txtNoStruk.Enabled = false;
            this.txtNoStruk.Location = new System.Drawing.Point(590, 65);
            this.txtNoStruk.Name = "txtNoStruk";
            this.txtNoStruk.Size = new System.Drawing.Size(200, 20);
            this.txtNoStruk.TabIndex = 1;
            //
            // Label2
            //
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(447, 100);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(70, 13);
            this.Label2.TabIndex = 15;
            this.Label2.Text = "Tanggal Masuk";
            //
            // dtpTglMasuk
            //
            this.dtpTglMasuk.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dtpTglMasuk.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTglMasuk.Location = new System.Drawing.Point(590, 97);
            this.dtpTglMasuk.Name = "dtpTglMasuk";
            this.dtpTglMasuk.Size = new System.Drawing.Size(200, 20);
            this.dtpTglMasuk.TabIndex = 2;
            //
            // Label3
            //
            this.Label3.AutoSize = true;
            this.Label3.Location = new System.Drawing.Point(447, 132);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(76, 13);
            this.Label3.TabIndex = 14;
            this.Label3.Text = "Nomor Member";
            //
            // txtMemberID
            //
            this.txtMemberID.Enabled = false;
            this.txtMemberID.Location = new System.Drawing.Point(590, 129);
            this.txtMemberID.Name = "txtMemberID";
            this.txtMemberID.Size = new System.Drawing.Size(200, 20);
            this.txtMemberID.TabIndex = 3;
            //
            // Label4
            //
            this.Label4.AutoSize = true;
            this.Label4.Location = new System.Drawing.Point(447, 164);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(60, 13);
            this.Label4.TabIndex = 13;
            this.Label4.Text = "Rate Parkir";
            //
            // txtRateParkir
            //
            this.txtRateParkir.Location = new System.Drawing.Point(590, 161);
            this.txtRateParkir.Name = "txtRateParkir";
            this.txtRateParkir.Size = new System.Drawing.Size(200, 20);
            this.txtRateParkir.TabIndex = 4;
            this.txtRateParkir.Text = "0";
            //
            // Label5
            //
            this.Label5.AutoSize = true;
            this.Label5.Location = new System.Drawing.Point(447, 196);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(55, 13);
            this.Label5.TabIndex = 12;
            this.Label5.Text = "Fee PerJam";
            //
            // txtFeePerJam
            //
            this.txtFeePerJam.Location = new System.Drawing.Point(590, 193);
            this.txtFeePerJam.Name = "txtFeePerJam";
            this.txtFeePerJam.Size = new System.Drawing.Size(200, 20);
            this.txtFeePerJam.TabIndex = 5;
            this.txtFeePerJam.Text = "0";
            //
            // btnSimpan
            //
            this.btnSimpan.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.btnSimpan.Location = new System.Drawing.Point(447, 232);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(343, 50);
            this.btnSimpan.TabIndex = 6;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            //
            // FlowLayoutPanel1
            //
            this.FlowLayoutPanel1.Controls.Add(this.btnHapus);
            this.FlowLayoutPanel1.Controls.Add(this.btnReset);
            this.FlowLayoutPanel1.Location = new System.Drawing.Point(447, 288);
            this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
            this.FlowLayoutPanel1.Size = new System.Drawing.Size(343, 34);
            this.FlowLayoutPanel1.TabIndex = 7;
            //
            // btnHapus
            //
            this.btnHapus.Location = new System.Drawing.Point(3, 3);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(165, 25);
            this.btnHapus.TabIndex = 0;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            //
            // btnReset
            //
            this.btnReset.Location = new System.Drawing.Point(174, 3);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(165, 25);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            //
            // frmParkirMasuk
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(817, 380);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.FlowLayoutPanel3);
            this.Controls.Add(this.lblNoPolisi);
            this.Controls.Add(this.cboNoPolisi);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.txtNoStruk);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.dtpTglMasuk);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.txtMemberID);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.txtRateParkir);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.txtFeePerJam);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.FlowLayoutPanel1);
            this.Name = "frmParkirMasuk";
            this.Text = "Parkir - MASUK";
            this.Load += new System.EventHandler(this.frmParkirMasuk_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.FlowLayoutPanel3.ResumeLayout(false);
            this.FlowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tslPesan;
        internal System.Windows.Forms.DataGridView dgv;
        internal System.Windows.Forms.FlowLayoutPanel FlowLayoutPanel3;
        internal System.Windows.Forms.Button btnReload;
        internal System.Windows.Forms.Label lblNoPolisi;
        internal System.Windows.Forms.ComboBox cboNoPolisi;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.TextBox txtNoStruk;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.DateTimePicker dtpTglMasuk;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.TextBox txtMemberID;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.TextBox txtRateParkir;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.TextBox txtFeePerJam;
        internal System.Windows.Forms.Button btnSimpan;
        internal System.Windows.Forms.FlowLayoutPanel FlowLayoutPanel1;
        internal System.Windows.Forms.Button btnHapus;
        internal System.Windows.Forms.Button btnReset;
    }
}
