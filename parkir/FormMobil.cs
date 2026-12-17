using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;                       //
using static parkir.Program;            //

namespace parkir
{
    public partial class FormMobil : Form
    {
        string connString = GlobalVar.connString;       //

        public FormMobil()
        {
            InitializeComponent();
        }

        private void LoadData()                         //
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    string query = "SELECT MobilID, NoPolisi, Catatan, MemberID FROM mobil";        // SESUAIKAN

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

        private void ShowPesan(string pesan, bool bErr = false)     //
        {
            if (bErr)
            {
                tslPesan.BackColor = Color.Red;
            }
            else
            {
                tslPesan.BackColor = Color.Transparent;
            }
            tslPesan.Text = pesan;
            timer1.Start();
        }

        private void ResetUI()                              // SESUAIKAN
        {
            txtMobilID.Text = "";
            txtNoPolisi.Text = "";
            txtCatatan.Text = "";
            lstMemberID.ClearSelected();

            FillMemberID();
        }

        private void FormMobil_Load(object sender, EventArgs e)     //
        {
            tslPesan.Text = "";
            LoadData();
            ResetUI();
        }

        private void btnReload_Click(object sender, EventArgs e)    //
        {
            LoadData();
        }

        private void btnReset_Click(object sender, EventArgs e)     //
        {
            ResetUI();
        }

        private void FillMemberID()
        {
            using (var conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT MemberID FROM Member;";
                    using (var cmd = new MySqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        lstMemberID.Items.Clear();

                        while (reader.Read())
                        {
                            lstMemberID.Items.Add(reader["MemberID"].ToString());
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    ShowPesan("Kesalahan database: " + ex.Message, true);
                }
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string pesan;

            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    string sql = @"
                        INSERT INTO mobil
                        (MobilID, NoPolisi, Catatan, MemberID)
                        VALUES
                        (@MobilID, @NoPolisi, @Catatan, @MemberID)
                        ON DUPLICATE KEY UPDATE
                            NoPolisi = @NoPolisi,
                            Catatan = @Catatan,
                            MemberID = @MemberID";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MobilID", txtMobilID.Text);
                        cmd.Parameters.AddWithValue("@NoPolisi", txtNoPolisi.Text);
                        cmd.Parameters.AddWithValue("@Catatan", txtCatatan.Text);
                        cmd.Parameters.AddWithValue("@MemberID", lstMemberID.Text);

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

        private void LoadRecord(string memberID)
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = @"SELECT MobilID, NoPolisi, Catatan, MemberID 
                        FROM mobil WHERE MobilID=@MobilID";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MobilID", memberID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Isi textbox sesuai hasil query
                                txtMobilID.Text = reader["MobilID"].ToString();
                                txtNoPolisi.Text = reader["NoPolisi"].ToString();
                                txtCatatan.Text = reader["Catatan"].ToString();
                                lstMemberID.Text = reader["MemberID"].ToString();
                            }
                        }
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

        private void lstMemberID_SelectedIndexChanged(object sender, EventArgs e)
        {
			if (lstMemberID.SelectedItem == null)
				return;

			string memberID = lstMemberID.SelectedItem.ToString();

			using (var conn = new MySqlConnection(connString))
			using (var cmd = new MySqlCommand(
				"SELECT NamaMember FROM member WHERE MemberID = @MemberID", conn))
			{
				cmd.Parameters.AddWithValue("@MemberID", memberID);

				conn.Open();

				object hasil = cmd.ExecuteScalar();

				txtNamaMember.Text = hasil == DBNull.Value || hasil == null
					? "" : hasil.ToString();
			}
		}
    }
}
