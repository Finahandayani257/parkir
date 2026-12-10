using System;
using System.Data;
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

        // Jam berjalan: Tanggal Masuk mengikuti waktu sekarang selama input baru
        private void timer2_Tick(object sender, EventArgs e)
        {
            dtpTglMasuk.Value = DateTime.Now;
        }

        private void MulaiJam()
        {
            dtpTglMasuk.Enabled = false;
            dtpTglMasuk.Value = DateTime.Now;
            timer2.Start();
        }

        private void BerhentiJam()
        {
            timer2.Stop();
            dtpTglMasuk.Enabled = true;
        }

        private void FillNoPolisi()
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand("SELECT NoPolisi FROM mobil ORDER BY NoPolisi", conn))
                {
                    conn.Open();
                    cboNoPolisi.Items.Clear();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cboNoPolisi.Items.Add(reader["NoPolisi"].ToString());
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                ShowPesan("Kesalahan database: " + ex.Message, true);
            }
        }

        // Nomor struk otomatis: P + yyyyMMddHHmmss
        private string BuatNoStruk()
        {
            return "P" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        private void ResetUI()
        {
            txtNoStruk.Text = BuatNoStruk();
            cboNoPolisi.SelectedIndex = -1;
            cboNoPolisi.Text = "";
            MulaiJam();
            txtMemberID.Text = "";
            txtRateParkir.Text = "0";
            txtFeePerJam.Text = "0";

            FillNoPolisi();
            cboNoPolisi.Focus();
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

        // Pilih No Polisi -> Nomor Member terisi otomatis dari tabel mobil
        private void cboNoPolisi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboNoPolisi.SelectedItem == null)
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
                    cmd.Parameters.AddWithValue("@NoPolisi", cboNoPolisi.SelectedItem.ToString());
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
            if (string.IsNullOrWhiteSpace(cboNoPolisi.Text))
            {
                ShowPesan("No Polisi harus diisi!", true);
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
                        cmd.Parameters.AddWithValue("@NoPolisi", cboNoPolisi.Text);
                        cmd.Parameters.AddWithValue("@TglMasuk", dtpTglMasuk.Value);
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
                        cboNoPolisi.Text = r["NoPolisi"].ToString();
                        txtMemberID.Text = r["MemberID"].ToString();
                        txtRateParkir.Text = r["RateParkir"].ToString();
                        txtFeePerJam.Text = r["FeePerJam"].ToString();

                        // Data lama: jam berhenti agar menampilkan waktu masuk yang tersimpan
                        BerhentiJam();
                        dtpTglMasuk.Value = r["TglMasuk"] == DBNull.Value
                            ? DateTime.Now
                            : Convert.ToDateTime(r["TglMasuk"]);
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
