using System;
using System.Data;
using System.Drawing;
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

        private void LoadData()
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    string query = "SELECT MemberID, Nama, Alamat, NoKTP, TglJoin, Tipe, Deposit FROM member";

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

        private void ResetUI()
        {
            txtMemberID.Clear();
            txtNama.Clear();
            txtAlamat.Clear();
            txtNoKTP.Clear();
            dtpTglJoin.Value = DateTime.Today;
            txtDeposit.Text = "0";
            lstTipe.SelectedIndex = 0;
        }

        private void frmMember_Load(object sender, EventArgs e)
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
            if (string.IsNullOrWhiteSpace(txtMemberID.Text) || string.IsNullOrWhiteSpace(txtNama.Text))
            {
                ShowPesan("Nomor Member dan Nama wajib diisi.", true);
                return;
            }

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
                            Nama = @Nama,
                            Alamat = @Alamat,
                            NoKTP = @NoKTP,
                            TglJoin = @TglJoin,
                            Tipe = @Tipe,
                            Deposit = @Deposit";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        decimal.TryParse(txtDeposit.Text, out decimal deposit);

                        cmd.Parameters.AddWithValue("@MemberID", txtMemberID.Text);
                        cmd.Parameters.AddWithValue("@Nama", txtNama.Text);
                        cmd.Parameters.AddWithValue("@Alamat", txtAlamat.Text);
                        cmd.Parameters.AddWithValue("@NoKTP", txtNoKTP.Text);
                        cmd.Parameters.AddWithValue("@TglJoin", dtpTglJoin.Value.Date);
                        cmd.Parameters.AddWithValue("@Tipe", lstTipe.Text);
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
                ShowPesan("Terjadi kesalahan: " + ex.Message, true);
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

        private void LoadRecord(string memberID)
        {
            string sql = @"SELECT MemberID, Nama, Alamat, NoKTP, TglJoin, Tipe, Deposit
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
                        txtDeposit.Text = r["Deposit"].ToString();
                        lstTipe.Text = r["Tipe"].ToString();

                        dtpTglJoin.Value = r["TglJoin"] == DBNull.Value
                            ? DateTime.Today
                            : Convert.ToDateTime(r["TglJoin"]);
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
                string memberID = Convert.ToString(dgv.Rows[e.RowIndex].Cells["MemberID"].Value);

                if (!string.IsNullOrEmpty(memberID))
                {
                    LoadRecord(memberID);
                    ShowPesan("Load Kode Member : " + memberID);
                }
            }
        }
    }
}
