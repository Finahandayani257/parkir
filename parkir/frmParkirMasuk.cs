using System;
using System.Data;
using System.Globalization;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using static parkir.Program;

namespace parkir
{
    public partial class frmParkirMasuk : Form
    {
        string connString = GlobalVar.connString;

        public frmParkirMasuk()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    string query = @"SELECT NoStruk, NoPolisi, TglMasuk, MemberID, RateParkir, FeePerJam
                                     FROM parkir ORDER BY TglMasuk DESC";   // SESUAIKAN nama tabel/kolom

                    using (var adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgv.DataSource = dt;
                        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    }
                }
            }
            catch (MySqlException ex)
            {
                ShowPesan("Kesalahan database: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan: " + ex.Message, true);
            }
        }

        private void ShowPesan(string pesan, bool bErr = false)
        {
            tslPesan.BackColor = bErr ? Color.Red : Color.Transparent;
            tslPesan.Text = pesan;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            tslPesan.Text = "";
            tslPesan.BackColor = Color.Transparent;
        }

        const string FormatTgl = "dd/MM/yyyy HH:mm:ss";

        private string TglKeText(DateTime tgl)
        {
            return tgl.ToString(FormatTgl, CultureInfo.InvariantCulture);
        }

        // Jam berjalan: tampil di tombol Simpan, Tanggal Masuk ikut waktu sekarang
        private void TampilJam()
        {
            DateTime sekarang = DateTime.Now;
            txtTglMasuk.Text = TglKeText(sekarang);
            btnSimpan.Text = "Simpan  " + sekarang.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            TampilJam();
        }

        private void MulaiJam()
        {
            txtTglMasuk.ReadOnly = true;
            TampilJam();
            timer2.Start();
        }

        private void BerhentiJam()
        {
            timer2.Stop();
            btnSimpan.Text = "Simpan";
            txtTglMasuk.ReadOnly = false;
        }

        // Nomor struk otomatis: P + yyyyMMddHHmmss
        private string BuatNoStruk()
        {
            return "P" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        private void ResetUI()
        {
            txtNoStruk.Text = BuatNoStruk();
            txtNoPolisi.Clear();
            MulaiJam();
            txtMemberID.Text = "";
            txtRateParkir.Text = "0";
            txtFeePerJam.Text = "0";

            txtNoPolisi.Focus();
        }

        private void frmParkirMasuk_Load(object sender, EventArgs e)
        {
            tslPesan.Text = "";
            LoadData();
            ResetUI();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetUI();
        }

        // Selesai mengetik No Polisi -> Nomor Member terisi otomatis dari tabel mobil
        private void txtNoPolisi_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNoPolisi.Text))
            {
                txtMemberID.Text = "";
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand(
                    "SELECT `Member` FROM mobil WHERE NoPolisi = @NoPolisi", conn))
                {
                    cmd.Parameters.AddWithValue("@NoPolisi", txtNoPolisi.Text.Trim());
                    conn.Open();

                    object hasil = cmd.ExecuteScalar();
                    txtMemberID.Text = (hasil == null || hasil == DBNull.Value) ? "" : hasil.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan: " + ex.Message, true);
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNoPolisi.Text))
            {
                ShowPesan("No Polisi harus diisi!", true);
                return;
            }

            // Klik Simpan -> timer2 berhenti, waktu saat itu menjadi Tanggal Masuk
            bool jamBerjalan = timer2.Enabled;
            if (jamBerjalan)
            {
                timer2.Stop();
                txtTglMasuk.Text = TglKeText(DateTime.Now);
                btnSimpan.Text = "Simpan";
            }

            if (!DateTime.TryParseExact(txtTglMasuk.Text, FormatTgl, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime tglMasuk))
            {
                ShowPesan("Format Tanggal Masuk harus dd/MM/yyyy HH:mm:ss", true);
                if (jamBerjalan) timer2.Start();
                return;
            }

            string pesan;

            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    string sql = @"
                        INSERT INTO parkir
                        (NoStruk, NoPolisi, TglMasuk, MemberID, RateParkir, FeePerJam)
                        VALUES
                        (@NoStruk, @NoPolisi, @TglMasuk, @MemberID, @RateParkir, @FeePerJam)
                        ON DUPLICATE KEY UPDATE
                            NoPolisi = @NoPolisi,
                            TglMasuk = @TglMasuk,
                            MemberID = @MemberID,
                            RateParkir = @RateParkir,
                            FeePerJam = @FeePerJam";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        decimal.TryParse(txtRateParkir.Text, out decimal rate);
                        decimal.TryParse(txtFeePerJam.Text, out decimal fee);

                        cmd.Parameters.AddWithValue("@NoStruk", txtNoStruk.Text);
                        cmd.Parameters.AddWithValue("@NoPolisi", txtNoPolisi.Text.Trim());
                        cmd.Parameters.AddWithValue("@TglMasuk", tglMasuk);
                        cmd.Parameters.AddWithValue("@MemberID",
                            string.IsNullOrEmpty(txtMemberID.Text) ? (object)DBNull.Value : txtMemberID.Text);
                        cmd.Parameters.AddWithValue("@RateParkir", rate);
                        cmd.Parameters.AddWithValue("@FeePerJam", fee);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }

                    pesan = GlobalVar.psnBG_SimpanOK;
                    LoadData();
                }
                ShowPesan(pesan);
            }
            catch (Exception ex)
            {
                if (jamBerjalan) timer2.Start();    // gagal simpan -> jam lanjut
                ShowPesan("Terjadi kesalahan: " + ex.Message, true);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand("DELETE FROM parkir WHERE NoStruk = @NoStruk", conn))
                {
                    cmd.Parameters.AddWithValue("@NoStruk", txtNoStruk.Text);
                    conn.Open();

                    ShowPesan(cmd.ExecuteNonQuery() > 0
                        ? "Data berhasil dihapus!"
                        : "Data tidak ditemukan.");
                }
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan: " + ex.Message, true);
            }

            LoadData();
        }

        private void LoadRecord(string noStruk)
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand(
                    @"SELECT NoStruk, NoPolisi, TglMasuk, MemberID, RateParkir, FeePerJam
                      FROM parkir WHERE NoStruk = @NoStruk", conn))
                {
                    cmd.Parameters.AddWithValue("@NoStruk", noStruk);
                    conn.Open();

                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return;

                        txtNoStruk.Text = r["NoStruk"].ToString();
                        txtNoPolisi.Text = r["NoPolisi"].ToString();
                        txtMemberID.Text = r["MemberID"].ToString();
                        txtRateParkir.Text = r["RateParkir"].ToString();
                        txtFeePerJam.Text = r["FeePerJam"].ToString();

                        // Data lama: jam berhenti agar menampilkan waktu masuk yang tersimpan
                        BerhentiJam();
                        txtTglMasuk.Text = TglKeText(r["TglMasuk"] == DBNull.Value
                            ? DateTime.Now
                            : Convert.ToDateTime(r["TglMasuk"]));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan: " + ex.Message, true);
            }
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string noStruk = Convert.ToString(dgv.Rows[e.RowIndex].Cells["NoStruk"].Value);

                if (!string.IsNullOrEmpty(noStruk))
                {
                    LoadRecord(noStruk);
                    ShowPesan("Load No Struk : " + noStruk);
                }
            }
        }
    }
}
