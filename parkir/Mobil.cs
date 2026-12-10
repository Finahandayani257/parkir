using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        private void ShowPesan(string pesan, bool bErr = false)
        {
            if (bErr)
            {
                statusStrip1.BackColor = Color.Red;
            }
            else
            {
                statusStrip1.BackColor = Color.Transparent;
            }
            toolStripStatusLabel1.Text = pesan;
            timer1.Start();
        }

        private void Mobil_Load(object sender, EventArgs e)
        {
            timer1.Interval = 4000;
            timer1.Enabled = false;
            toolStripStatusLabel1.Text = "";

            LoadData();
            ResetForm();
        }

        private void LoadData()
        {
            using (var conn = new MySqlConnection(connString))
            {
                string query = "SELECT MobilID, NoPolisi, Catatan, NoKTP, `Member` FROM mobil";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridView1.DataSource = dt;
                        }
                    }
                    catch (MySqlException ex)
                    {
                        ShowPesan("Kesalahan Database: " + ex.Message, true);
                    }
                    catch (Exception ex)
                    {
                        ShowPesan("Terjadi Kesalahan: " + ex.Message, true);
                    }
                    finally
                    {
                        if (conn.State == ConnectionState.Open)
                        {
                            conn.Close();
                        }
                    }
                }
            }
        }

        private void ResetForm()
        {
            txtMobilID.Text = "";
            txtNoPolisi.Text = "";
            txtCatatan.Text = "";
            txtNoKTP.Text = "";
            listBox1.SelectedIndex = 0;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = "";
            timer1.Stop();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string pesan;

            if (string.IsNullOrWhiteSpace(txtMobilID.Text) || string.IsNullOrWhiteSpace(txtNoPolisi.Text))
            {
                ShowPesan("Nomor Mobil dan No Polisi wajib diisi.", true);
                return;
            }
            if (listBox1.SelectedItem == null)
            {
                ShowPesan("Pilih Member.", true);
                return;
            }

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
                        NoPolisi = VALUES(NoPolisi),
                        Catatan = VALUES(Catatan),
                        NoKTP = VALUES(NoKTP),
                        `Member` = VALUES(`Member`)";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MobilID", txtMobilID.Text);
                        cmd.Parameters.AddWithValue("@NoPolisi", txtNoPolisi.Text);
                        cmd.Parameters.AddWithValue("@Catatan", txtCatatan.Text);
                        cmd.Parameters.AddWithValue("@NoKTP", txtNoKTP.Text);
                        cmd.Parameters.AddWithValue("@Member", listBox1.SelectedItem.ToString());

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }

                    pesan = GlobalVar.psnBG_SimpanOK;
                    LoadData();
                    ResetForm();
                }
                ShowPesan(pesan);
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan saat menyimpan data. " + ex.Message, true);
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
                        ? "Data berhasil dihapus."
                        : "Data tidak ditemukan.");
                }
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan saat menghapus data. " + ex.Message, true);
            }

            LoadData();
            ResetForm();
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
                    }
                }
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan saat memuat data. " + ex.Message, true);
            }
        }


        private void FillMemberID()
        {
            listBox1.Items.Clear();
            using (var conn = new MySqlConnection(connString))
            {
                string query = "SELECT MemberID FROM member";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                listBox1.Items.Add(reader["MemberID"].ToString());
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        ShowPesan("Kesalahan Database: " + ex.Message, true);
                    }
                    catch (Exception ex)
                    {
                        ShowPesan("Terjadi Kesalahan: " + ex.Message, true);
                    }
                }
            }
        }
    }
}

                    