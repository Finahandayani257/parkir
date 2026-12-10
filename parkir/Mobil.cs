using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using static parkir.Program;

namespace parkir
{
    public partial class Mobil : Form
    {
        string connString = GlobalVar.connString;

        public Mobil()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    string query = "SELECT MobilID, NoPolisi, Catatan, NoKTP, `Member` FROM mobil";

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

        private void FillMember()
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand("SELECT MemberID FROM member ORDER BY MemberID", conn))
                {
                    conn.Open();
                    lstMember.Items.Clear();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lstMember.Items.Add(reader["MemberID"].ToString());
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                ShowPesan("Kesalahan database: " + ex.Message, true);
            }
        }

        private void ResetUI()
        {
            txtMobilID.Clear();
            txtNoPolisi.Clear();
            txtCatatan.Clear();
            txtNoKTP.Clear();
            txtNamaMember.Clear();

            FillMember();
            lstMember.ClearSelected();
        }

        private void Mobil_Load(object sender, EventArgs e)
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

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMobilID.Text) || string.IsNullOrWhiteSpace(txtNoPolisi.Text))
            {
                ShowPesan("Nomor Mobil dan No. Polisi wajib diisi.", true);
                return;
            }

            if (lstMember.SelectedItem == null)
            {
                ShowPesan("Pilih Member.", true);
                return;
            }

            string pesan;

            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    string sql = @"
                        INSERT INTO mobil
                        (MobilID, NoPolisi, Catatan, NoKTP, `Member`)
                        VALUES
                        (@MobilID, @NoPolisi, @Catatan, @NoKTP, @Member)
                        ON DUPLICATE KEY UPDATE
                            NoPolisi = @NoPolisi,
                            Catatan = @Catatan,
                            NoKTP = @NoKTP,
                            `Member` = @Member";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MobilID", txtMobilID.Text);
                        cmd.Parameters.AddWithValue("@NoPolisi", txtNoPolisi.Text);
                        cmd.Parameters.AddWithValue("@Catatan", txtCatatan.Text);
                        cmd.Parameters.AddWithValue("@NoKTP", txtNoKTP.Text);
                        cmd.Parameters.AddWithValue("@Member", lstMember.SelectedItem.ToString());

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
                using (var cmd = new MySqlCommand("DELETE FROM mobil WHERE MobilID = @MobilID", conn))
                {
                    cmd.Parameters.AddWithValue("@MobilID", txtMobilID.Text);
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

        private void LoadRecord(string mobilID)
        {
            string sql = @"SELECT MobilID, NoPolisi, Catatan, NoKTP, `Member`
                           FROM mobil WHERE MobilID = @MobilID";

            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MobilID", mobilID);
                    conn.Open();

                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return;

                        txtMobilID.Text = r["MobilID"].ToString();
                        txtNoPolisi.Text = r["NoPolisi"].ToString();
                        txtCatatan.Text = r["Catatan"].ToString();
                        txtNoKTP.Text = r["NoKTP"].ToString();
                        lstMember.SelectedItem = r["Member"].ToString();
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
                string mobilID = Convert.ToString(dgv.Rows[e.RowIndex].Cells["MobilID"].Value);

                if (!string.IsNullOrEmpty(mobilID))
                {
                    LoadRecord(mobilID);
                    ShowPesan("Load Kode Mobil : " + mobilID);
                }
            }
        }

        // Pilih Member -> Nama Member tampil otomatis
        private void lstMember_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMember.SelectedItem == null)
            {
                txtNamaMember.Clear();
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand(
                    "SELECT Nama FROM member WHERE MemberID = @MemberID", conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", lstMember.SelectedItem.ToString());
                    conn.Open();

                    object hasil = cmd.ExecuteScalar();
                    txtNamaMember.Text = (hasil == null || hasil == DBNull.Value) ? "" : hasil.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan: " + ex.Message, true);
            }
        }
    }
}
