namespace parkir
{
    partial class frmMember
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
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tslPesan = new System.Windows.Forms.ToolStripStatusLabel();
            this.FlowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.Label8 = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.FlowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnReload = new System.Windows.Forms.Button();
            this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.Label1 = new System.Windows.Forms.Label();
            this.txtMemberID = new System.Windows.Forms.TextBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtAlamat = new System.Windows.Forms.TextBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.txtNoKTP = new System.Windows.Forms.TextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.dtpTglJoin = new System.Windows.Forms.DateTimePicker();
            this.Label5 = new System.Windows.Forms.Label();
            this.txtDeposit = new System.Windows.Forms.TextBox();
            this.Label7 = new System.Windows.Forms.Label();
            this.lstTipe = new System.Windows.Forms.ListBox();
            this.statusStrip1.SuspendLayout();
            this.FlowLayoutPanel2.SuspendLayout();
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
            // statusStrip1
            //
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslPesan});
            this.statusStrip1.Location = new System.Drawing.Point(0, 323);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(800, 22);
            this.statusStrip1.TabIndex = 20;
            this.statusStrip1.Text = "statusStrip1";
            //
            // tslPesan
            //
            this.tslPesan.Name = "tslPesan";
            this.tslPesan.Size = new System.Drawing.Size(118, 17);
            this.tslPesan.Text = "toolStripStatusLabel1";
            //
            // FlowLayoutPanel2
            //
            this.FlowLayoutPanel2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.FlowLayoutPanel2.Controls.Add(this.Label8);
            this.FlowLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.FlowLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.FlowLayoutPanel2.Name = "FlowLayoutPanel2";
            this.FlowLayoutPanel2.Size = new System.Drawing.Size(800, 40);
            this.FlowLayoutPanel2.TabIndex = 19;
            //
            // Label8
            //
            this.Label8.AutoSize = true;
            this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F);
            this.Label8.Location = new System.Drawing.Point(3, 0);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(122, 33);
            this.Label8.TabIndex = 0;
            this.Label8.Text = "Member";
            //
            // dgv
            //
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(15, 55);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersWidth = 62;
            this.dgv.Size = new System.Drawing.Size(424, 213);
            this.dgv.TabIndex = 18;
            this.dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellDoubleClick);
            //
            // FlowLayoutPanel3
            //
            this.FlowLayoutPanel3.Controls.Add(this.btnReload);
            this.FlowLayoutPanel3.Location = new System.Drawing.Point(15, 274);
            this.FlowLayoutPanel3.Name = "FlowLayoutPanel3";
            this.FlowLayoutPanel3.Size = new System.Drawing.Size(424, 34);
            this.FlowLayoutPanel3.TabIndex = 17;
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
            // FlowLayoutPanel1
            //
            this.FlowLayoutPanel1.Controls.Add(this.btnSimpan);
            this.FlowLayoutPanel1.Controls.Add(this.btnHapus);
            this.FlowLayoutPanel1.Controls.Add(this.btnReset);
            this.FlowLayoutPanel1.Location = new System.Drawing.Point(466, 274);
            this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
            this.FlowLayoutPanel1.Size = new System.Drawing.Size(317, 34);
            this.FlowLayoutPanel1.TabIndex = 16;
            //
            // btnSimpan
            //
            this.btnSimpan.Location = new System.Drawing.Point(3, 3);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(98, 25);
            this.btnSimpan.TabIndex = 0;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            //
            // btnHapus
            //
            this.btnHapus.Location = new System.Drawing.Point(107, 3);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(98, 25);
            this.btnHapus.TabIndex = 1;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            //
            // btnReset
            //
            this.btnReset.Location = new System.Drawing.Point(211, 3);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(98, 25);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            //
            // Label1
            //
            this.Label1.AutoSize = true;
            this.Label1.Location = new System.Drawing.Point(466, 55);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(79, 13);
            this.Label1.TabIndex = 15;
            this.Label1.Text = "Nomor Member";
            //
            // txtMemberID
            //
            this.txtMemberID.Location = new System.Drawing.Point(585, 55);
            this.txtMemberID.Name = "txtMemberID";
            this.txtMemberID.Size = new System.Drawing.Size(190, 20);
            this.txtMemberID.TabIndex = 0;
            //
            // Label2
            //
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(466, 81);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(35, 13);
            this.Label2.TabIndex = 14;
            this.Label2.Text = "Nama";
            //
            // txtNama
            //
            this.txtNama.Location = new System.Drawing.Point(585, 81);
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(190, 20);
            this.txtNama.TabIndex = 1;
            //
            // Label4
            //
            this.Label4.AutoSize = true;
            this.Label4.Location = new System.Drawing.Point(466, 107);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(39, 13);
            this.Label4.TabIndex = 13;
            this.Label4.Text = "Alamat";
            //
            // txtAlamat
            //
            this.txtAlamat.Location = new System.Drawing.Point(585, 107);
            this.txtAlamat.Name = "txtAlamat";
            this.txtAlamat.Size = new System.Drawing.Size(190, 20);
            this.txtAlamat.TabIndex = 2;
            //
            // Label3
            //
            this.Label3.AutoSize = true;
            this.Label3.Location = new System.Drawing.Point(466, 133);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(62, 13);
            this.Label3.TabIndex = 12;
            this.Label3.Text = "Nomor KTP";
            //
            // txtNoKTP
            //
            this.txtNoKTP.Location = new System.Drawing.Point(585, 133);
            this.txtNoKTP.Name = "txtNoKTP";
            this.txtNoKTP.Size = new System.Drawing.Size(190, 20);
            this.txtNoKTP.TabIndex = 3;
            //
            // Label6
            //
            this.Label6.AutoSize = true;
            this.Label6.Location = new System.Drawing.Point(466, 159);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(78, 13);
            this.Label6.TabIndex = 11;
            this.Label6.Text = "Tanggal Daftar";
            //
            // dtpTglJoin
            //
            this.dtpTglJoin.Location = new System.Drawing.Point(585, 159);
            this.dtpTglJoin.Name = "dtpTglJoin";
            this.dtpTglJoin.Size = new System.Drawing.Size(190, 20);
            this.dtpTglJoin.TabIndex = 4;
            //
            // Label5
            //
            this.Label5.AutoSize = true;
            this.Label5.Location = new System.Drawing.Point(466, 185);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(43, 13);
            this.Label5.TabIndex = 10;
            this.Label5.Text = "Deposit";
            //
            // txtDeposit
            //
            this.txtDeposit.Location = new System.Drawing.Point(585, 185);
            this.txtDeposit.Name = "txtDeposit";
            this.txtDeposit.Size = new System.Drawing.Size(190, 20);
            this.txtDeposit.TabIndex = 5;
            this.txtDeposit.Text = "0";
            //
            // Label7
            //
            this.Label7.AutoSize = true;
            this.Label7.Location = new System.Drawing.Point(466, 211);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(28, 13);
            this.Label7.TabIndex = 9;
            this.Label7.Text = "Tipe";
            //
            // lstTipe
            //
            this.lstTipe.FormattingEnabled = true;
            this.lstTipe.Items.AddRange(new object[] {
            "1",
            "2",
            "3"});
            this.lstTipe.Location = new System.Drawing.Point(585, 211);
            this.lstTipe.Name = "lstTipe";
            this.lstTipe.Size = new System.Drawing.Size(190, 43);
            this.lstTipe.TabIndex = 6;
            //
            // frmMember
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 345);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.FlowLayoutPanel2);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.FlowLayoutPanel3);
            this.Controls.Add(this.FlowLayoutPanel1);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.txtMemberID);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.txtNama);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.txtAlamat);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.txtNoKTP);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.dtpTglJoin);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.txtDeposit);
            this.Controls.Add(this.Label7);
            this.Controls.Add(this.lstTipe);
            this.Name = "frmMember";
            this.Text = "Member";
            this.Load += new System.EventHandler(this.frmMember_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.FlowLayoutPanel2.ResumeLayout(false);
            this.FlowLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.FlowLayoutPanel3.ResumeLayout(false);
            this.FlowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tslPesan;
        internal System.Windows.Forms.FlowLayoutPanel FlowLayoutPanel2;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.DataGridView dgv;
        internal System.Windows.Forms.FlowLayoutPanel FlowLayoutPanel3;
        internal System.Windows.Forms.Button btnReload;
        internal System.Windows.Forms.FlowLayoutPanel FlowLayoutPanel1;
        internal System.Windows.Forms.Button btnSimpan;
        internal System.Windows.Forms.Button btnHapus;
        internal System.Windows.Forms.Button btnReset;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.TextBox txtMemberID;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.TextBox txtNama;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.TextBox txtAlamat;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.TextBox txtNoKTP;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.DateTimePicker dtpTglJoin;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.TextBox txtDeposit;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.ListBox lstTipe;
    }
}
