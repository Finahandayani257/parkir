using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static parkir.Program;

namespace parkir
{
    public partial class FormMember : Form
    {
        string connString = GlobalVar.connString;
        public FormMember()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    string query = "SELECT MemberID, NamaMember, Alamat, NoKtp FROM member";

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
        private void ResetUI()
        {
            txtMemberID.Clear();
            txtNamaMember.Clear();
            txtAlamat.Clear();
            txtNoKTP.Clear();
            dtpTglJoin.Value = DateTime.Today;
            lstTipe.SelectedIndex = 0;
            txtDeposit.Text = "0";
        }

        private void FormMember_Load(object sender, EventArgs e)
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
            string pesan;

            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    string sql = @"
                        INSERT INTO member
                        (MemberID, NamaMember, Alamat, NoKTP, TglJoin, Tipe, Deposit)
                        VALUES
                        (@MemberID, @NamaMember, @Alamat, @NoKTP, @TglJoin, @Tipe, @Deposit)
                        ON DUPLICATE KEY UPDATE
                            NamaMember = @NamaMember,
                            Alamat = @Alamat,
                            NoKTP = @NoKTP,
                            TglJoin = @TglJoin,
                            Tipe = @Tipe,
                            Deposit = @Deposit";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MemberID", txtMemberID.Text);
                        cmd.Parameters.AddWithValue("@NamaMember", txtNamaMember.Text);
                        cmd.Parameters.AddWithValue("@Alamat", txtAlamat.Text);
                        cmd.Parameters.AddWithValue("@NoKTP", txtNoKTP.Text);
                        cmd.Parameters.AddWithValue("@TglJoin", dtpTglJoin.Value.Date);
                        cmd.Parameters.AddWithValue("@Tipe", lstTipe.Text);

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
            string sql = @"SELECT MemberID, NamaMember, Alamat, NoKTP,
                   NULLIF(TglJoin, '0000-00-00') AS TglJoin, Tipe, Deposit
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
                        txtNamaMember.Text = r["NamaMember"].ToString();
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
