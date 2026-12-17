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
    public partial class FormParkirMasuk : Form
    {
		string connString = GlobalVar.connString;

		public FormParkirMasuk()
        {
            InitializeComponent();
			LoadRecord("1");
		}

        private void LoadData()
        {
			try
			{
				using (var conn = new MySqlConnection(connString))
				using (var cmd = new MySqlCommand(
					"SELECT StrukID, TglMasuk, NoPolisi FROM Parkir WHERE Status='m' ORDER BY StrukID DESC", conn))
				{
					conn.Open();

					DataTable dt = new DataTable();
					new MySqlDataAdapter(cmd).Fill(dt);

					dgv.DataSource = dt;
					dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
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
			timer2.Start();
		}

		private void ResetUI()
		{
			txtNoPolisi.Text = "";
			txtStrukID.Text = "";
			txtMemberID.Text = "";
			txtTglMasuk.Text = "";
			txtRateParkir.Text = GlobalVar.rateParkir.ToString();
			txtFeePerJam.Text = GlobalVar.feePerJam.ToString();
			btnSimpan.Enabled = true;
		}

        private void Timer1_Tick(object sender, EventArgs e)
        {
			btnSimpan.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		}

        private void FormParkirMasuk_Load(object sender, EventArgs e)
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
			txtNoPolisi.Focus();
		}

		private void LoadRecord(string strukID)
		{
			try
			{
				using (var conn = new MySqlConnection(connString))
				using (var cmd = new MySqlCommand(@"
                    SELECT strukID, noPolisi, memberID, tglMasuk, rateParkir, feePerJam
                    FROM parkir WHERE strukID=@strukID AND status='M'", conn))
				{
					cmd.Parameters.AddWithValue("@strukID", strukID);

					conn.Open();

					using (var reader = cmd.ExecuteReader())
					{
						if (reader.Read())
						{
							txtNoPolisi.Text = reader["NoPolisi"].ToString();
							txtStrukID.Text = reader["StrukID"].ToString();
							txtMemberID.Text = reader["MemberID"].ToString();
							txtTglMasuk.Text = reader["TglMasuk"].ToString();
							txtRateParkir.Text = reader["RateParkir"].ToString();
							txtFeePerJam.Text = reader["FeePerJam"].ToString();

							btnSimpan.Enabled = false;
						}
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
				string strukID = Convert.ToString(dgv.Rows[e.RowIndex].Cells["StrukID"].Value);

				if (!string.IsNullOrEmpty(strukID))
				{
					LoadRecord(strukID);
					ShowPesan("Load Kode Struk : " + strukID);
				}
			}
		}

        private void btnSimpan_Click(object sender, EventArgs e)
        {
			try
			{
				using (var conn = new MySqlConnection(connString))
				{
					conn.Open();

					string query = @"
                        INSERT INTO parkir
                            (strukID, noPolisi, memberID, tglMasuk, rateParkir, feePerJam, status)
                        SELECT
                            @strukID, @noPolisi, @memberID, @tglMasuk, @rateParkir, @feePerJam, 'M'
                        WHERE NOT EXISTS (
                            SELECT 1 FROM parkir
                            WHERE noPolisi = @noPolisi AND status = 'M'
                        )";

					using (var cmd = new MySqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@strukID", txtStrukID.Text);
						cmd.Parameters.AddWithValue("@noPolisi", txtNoPolisi.Text);
						cmd.Parameters.AddWithValue("@memberID", txtMemberID.Text);
						cmd.Parameters.AddWithValue("@tglMasuk", btnSimpan.Text);
						cmd.Parameters.AddWithValue("@rateParkir", txtRateParkir.Text);
						cmd.Parameters.AddWithValue("@feePerJam", txtFeePerJam.Text);

						int hasil = cmd.ExecuteNonQuery();

						ShowPesan(hasil > 0
							? "Kendaraan berhasil masuk parkiran!"
							: "Kendaraan masih tercatat berada di parkiran!", hasil == 0);
					}
				}

				LoadData();
				ResetUI();
			}
			catch (Exception ex)
			{
				ShowPesan("Terjadi kesalahan: " + ex.Message, true);
			}
		}

        private void btnHapus_Click(object sender, EventArgs e)
        {
			using (var a = new FormInputBox())
			{
				GlobalVar.labelInputBox = "Masukkan password : ";
				a.ShowDialog();
			}

			if (!GlobalVar.okInputBox || GlobalVar.nilaiInputBox != GlobalVar.pswHapusStruk)
				return;

			try
			{
				using (var conn = new MySqlConnection(connString))
				using (var cmd = new MySqlCommand(
					"DELETE FROM parkir WHERE strukID = @strukID", conn))
				{
					cmd.Parameters.AddWithValue("@strukID", txtStrukID.Text);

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
			ResetUI();
		}
    }
}
