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
    public partial class frmMember : Form
    {

        string connString = GlobalVar.connString;

        public frmMember()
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

        private void frmMember_Load(object sender, EventArgs e)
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
                string query = "SELECT MemberID, Nama, Alamat, NoHP FROM member";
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

                            DataGridViewColumn column = dataGridView1.Columns[0];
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
            txtMemberID.Text = "";
            txtNama.Text = "";
            txtAlamat.Text = "";
            txtNoKTP.Text = "";
            dtpTglJoin.Value = DateTime.Today;
            txtDeposit.Text = "";
            listBox1.SelectedItem = "0";
        }



        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void txtNama_TextChanged(object sender, EventArgs e)
        {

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

            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    string sql = @"
                        INSERT INTO member
                        (MemberID, Nama, Alamat, NoKTP, TglJoin, Tipe, Deposit)
                        VALUES
                        (@MemberID, @Nama, @Alamat, @NoKTP, @TglJoin, @Tipe, @Deposit)
                        ON DUPLICATE KEY UPDATE
                        NamaMember = VALUES(@Nama),
                        Alamat = VALUES(@Alamat),
                        NoKTP = VALUES(@NoKTP),
                        TglJoin = VALUES(@TglJoin),
                        Tipe = VALUES(@Tipe),
                        Deposit = VALUES(@Deposit)";


                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MemberID", txtMemberID.Text);
                        cmd.Parameters.AddWithValue("@Nama", txtNama.Text);
                        cmd.Parameters.AddWithValue("@Alamat", txtAlamat.Text);
                        cmd.Parameters.AddWithValue("@NoKTP", txtNoKTP.Text);
                        cmd.Parameters.AddWithValue("@TglJoin", dtpTglJoin.Value);
                        cmd.Parameters.AddWithValue("@Tipe", listBox1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Deposit", txtDeposit.Text);

                        decimal.TryParse(txtDeposit.Text, out decimal deposit);
                        cmd.Parameters.AddWithValue("@Deposit", deposit);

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
                ShowPesan("Terjadi kesalahan saat menyimpan data." + ex.Message, true);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand("DELETE FROM member WHERE MemberID = @MemberID", conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", txtMemberID.Text);

                    conn.Open();

                    ShowPesan(cmd.ExecuteNonQuery() > 0
                        ? "Data berhasil dihapus."
                        : "Data tidak ditemukan.");

                }


            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan saat menghapus data." + ex.Message, true);
            }

            LoadData();
        }

        private void LoadRecord(string memberID)
        {
            string sql = @"SELECT MemberID, Nama, Alamat, NoKTP,
                NULLIF(TglJoin, '0001-01-01') AS TglJoin,
                FROM member WHERE MemberID = @MemberID";

            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", memberID);
                    conn.Open();

                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return;

                        txtMemberID.Text = r["MemberID"].ToString();
                        txtNama.Text = r["Nama"].ToString();
                        txtAlamat.Text = r["Alamat"].ToString();
                        txtNoKTP.Text = r["NoKTP"].ToString();
                        dtpTglJoin.Value = r["TglJoin"] != DBNull.Value ? Convert.ToDateTime(r["TglJoin"]) : DateTime.Today;
                        listBox1.SelectedItem = r["Tipe"].ToString();
                        txtDeposit.Text = r["Deposit"].ToString();

                        dtpTglJoin.Value = r["TglJoin"] == DBNull.Value 
                            ? Convert.ToDateTime(r["TglJoin"]) 
                            : DateTime.Today;

                    }
                }
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan saat memuat data." + ex.Message, true);
            }
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string memberID = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells["MemberID"].Value);

                if (!string.IsNullOrEmpty(memberID))
                {
                    LoadRecord(memberID);
                    ShowPesan("Load Kode Member " + memberID);
                }
            }
        }
    }
}
