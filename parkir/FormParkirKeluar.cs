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
    public partial class FormParkirKeluar : Form
    {
        string connString = GlobalVar.connString;

        bool _siap = false;

        int _lama = 0;
        decimal _biayaParkir = 0;
        int _nginap = 0;
        decimal _biayaNginap = 0;
        decimal _denda = 0;
        decimal _total = 0;

        private void ResetUI()
        {
            _siap = false;
            _lama = 0;
            _biayaParkir = 0;
            _nginap = 0;
            _biayaNginap = 0;
            _denda = 0;
            _total = 0;

            txtNoPolisi.Text = "";
            txtStrukID.Text = "";
            txtMemberID.Text = "";
            txtTglMasuk.Text = "";
            txtRateParkir.Text = "1";
            txtFeePerJam.Text = "2000";

            txtTglKeluar.Text = "";
            txtLamaParkir.Text = "0";
            txtBiayaParkir.Text = "0";
            txtStrukHilang.Text = "0";
            chkStrukHilang.Checked = false;

            txtTotal.Text = "0";
            txtCash.Text = "0";
            txtKembalian.Text = "0";
            txtBiayaInap.Text = "0";
            txtLamaInap.Text = "0";

            btnKeluar.Enabled = false;
        }

        private void ShowPesan(string pesan, bool bErr = false)
        {
            tslPesan.BackColor = bErr ? Color.Red : Color.Transparent;
            tslPesan.Text = pesan;
            timer1.Start();
        }

        public FormParkirKeluar()
        {
            InitializeComponent();
        }

        private void FormParkirKeluar_Load(object sender, EventArgs e)
        {
            tslPesan.Text = "";
            timer1.Interval = 3000;
            timer1.Stop();

            LoadData();
            ResetUI();
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            tslPesan.Text = "";
            timer1.Stop();
        }

        private void cekTotalHari()
        {
            int hari = (DateTime.Parse(txtTglKeluar.Text) -
                DateTime.Parse(txtTglMasuk.Text)).Days;

            if (hari > 0)
            {
                txtLamaInap.Text = hari.ToString();
                txtBiayaInap.Text = GlobalVar.biayaMenginap.ToString();
                txtTotal.Text = (hari * GlobalVar.biayaMenginap).ToString();
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            ResetUI();
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string strukID = Convert.ToString(dgv.Rows[e.RowIndex].Cells["StrukID"].Value);

                if (!string.IsNullOrEmpty(strukID))
                {
                    LoadRecord(strukID);
                    if (_siap) ShowPesan("Load Kode Struk : " + strukID);
                }
            }
        }

        private void LoadRecord(string strukID)
        {
            ResetUI();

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

                            _siap = true;

                            btnKeluar.Enabled = true;
                        }
                    }
                }

                if (!_siap)
                {
                    ShowPesan("Data parkir tidak ditemukan atau kendaraan sudah keluar.", true);
                    return;
                }

                txtTglKeluar.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                cekTotalHari();
                HitungBiayaParkir();
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan: " + ex.Message, true);
            }
        }

        private void LoadData()
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand(
                    "SELECT StrukID, TglMasuk, NoPolisi FROM Parkir WHERE Status='M' ORDER BY StrukID DESC", conn))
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

        private void timer2_Tick(object sender, EventArgs e)
        {
            DateTime sekarang = DateTime.Now;
            txtTglKeluar.Text = sekarang.ToString("yyyy-MM-dd HH:mm:ss");

            if (_siap)
            {
                cekTotalHari();
                HitungBiayaParkir();
            }
        }

        private bool HitungBiayaParkir()
        {
            if (!DateTime.TryParse(txtTglMasuk.Text, out DateTime masuk) ||
                !DateTime.TryParse(txtTglKeluar.Text, out DateTime keluar))
                return false;

            if (keluar < masuk) return false;

            if (!double.TryParse(txtFeePerJam.Text, out double feePerJam) ||
                !double.TryParse(txtRateParkir.Text, out double rateParkir) ||
                !double.TryParse(txtCash.Text, out double cash))
                return false;

            double totalJam = (keluar - masuk).TotalHours;

            int lamaParkir = Math.Max(1, (int)totalJam);

            double biayaParkir = totalJam <= 0
                ? feePerJam
                : rateParkir * feePerJam * lamaParkir;

            double hilangStruk = 0;

            if (chkStrukHilang.Checked)
            {
                if (!double.TryParse(txtStrukHilang.Text, out hilangStruk))
                    return false;
            }

            int lamaInap = int.TryParse(txtLamaInap.Text, out int nLamaInap)
                ? nLamaInap : 0;

            double totalParkir;

            if (lamaInap > 0)
            {
                totalParkir = lamaInap * GlobalVar.biayaMenginap + hilangStruk;
                txtBiayaInap.Text = totalParkir.ToString();
            }
            else
            {
                totalParkir = biayaParkir + hilangStruk;
            }

            double kembalian = cash - totalParkir;

            _nginap = lamaInap;
            _biayaNginap = (decimal)(lamaInap * GlobalVar.biayaMenginap);
            _denda = (decimal)hilangStruk;

            ShowHitungan(lamaParkir, biayaParkir, totalParkir, kembalian);

            return true;
        }

        private void ShowHitungan(int lamaParkir, double biayaParkir, double totalParkir, double kembalian)
        {
            _lama = lamaParkir;
            _biayaParkir = (decimal)biayaParkir;
            _total = (decimal)totalParkir;

            txtLamaParkir.Text = lamaParkir.ToString();
            txtBiayaParkir.Text = biayaParkir.ToString("0");
            txtTotal.Text = totalParkir.ToString("0");
            txtKembalian.Text = kembalian.ToString("0");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetUI();
            txtStrukID.Focus();
        }

        private void LoadRecord(string kondisi, string nilai)
        {
            string sql = @"
                SELECT StrukID, NoPolisi, MemberID, TglMasuk, RateParkir, FeePerJam
                FROM parkir
                WHERE " + kondisi + @" AND Status='M'
                ORDER BY TglMasuk DESC
                LIMIT 1";

            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nilai", nilai);

                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            ShowPesan("Data parkir tidak ditemukan atau kendaraan sudah keluar.", true);
                            return;
                        }

                        txtStrukID.Text = reader["StrukID"].ToString();
                        txtNoPolisi.Text = reader["NoPolisi"].ToString();
                        txtMemberID.Text = reader["MemberID"].ToString();
                        txtTglMasuk.Text = reader["TglMasuk"].ToString();
                        txtRateParkir.Text = reader["RateParkir"].ToString();
                        txtFeePerJam.Text = reader["FeePerJam"].ToString();

                    }
                }

                _siap = true;
                btnKeluar.Enabled = true;
                txtTglKeluar.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                cekTotalHari();
                HitungBiayaParkir();
                txtCash.Focus();
                txtCash.SelectAll();

                ShowPesan("Load Kode Struk : " + txtStrukID.Text);
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan: " + ex.Message, true);
            }
        }

        private void btnLoadStruk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStrukID.Text))
            {
                ShowPesan("Isi Nomor Struk dulu.", true);
                return;
            }

            LoadRecord(txtStrukID.Text.Trim());
        }

        private void btnLoadPolisi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNoPolisi.Text))
            {
                ShowPesan("Isi No Polisi dulu.", true);
                return;
            }

            LoadRecord("NoPolisi = @nilai", txtNoPolisi.Text.Trim());
        }

        private void chkStrukHilang_CheckedChanged(object sender, EventArgs e)
        {
            txtStrukHilang.Text = chkStrukHilang.Checked ? GlobalVar.strukHilang.ToString() : "0";
            HitungBiayaParkir();
        }

        private void txtCash_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtCash.Text, out double lCash) &&
                double.TryParse(txtTotal.Text, out double lTotal))
            {
                txtKembalian.Text = (lCash - lTotal).ToString();
            }
            else
            {
                txtKembalian.Text = "0";
            }
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            if (!_siap)
            {
                ShowPesan("Load data parkir dulu (Nomor Struk / No Polisi).", true);
                return;
            }

            DateTime keluar = DateTime.Now;
            txtTglKeluar.Text = keluar.ToString("yyyy-MM-dd HH:mm:ss");
            cekTotalHari();
            if (!HitungBiayaParkir())
            {
                ShowPesan("Isi Cash dengan angka!", true);
                return;
            }

            decimal.TryParse(txtCash.Text, out decimal cash);
            if (cash < _total)
            {
                ShowPesan("Cash kurang dari Total Biaya Parkir!", true);
                return;
            }

            decimal kembalian = cash - _total;

            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    string query = @"
                        UPDATE parkir SET
                            Status      = 'K',
                            TglKeluar   = @tglKeluar,
                            LamaParkir  = @lamaParkir,
                            BiayaParkir = @biayaParkir,
                            Nginap      = @nginap,
                            BiayaNginap = @biayaNginap,
                            StrukHilang = @strukHilang,
                            Denda       = @denda,
                            TotalBayar  = @totalBayar,
                            Cash        = @cash,
                            Kembalian   = @kembalian
                        WHERE StrukID = @strukID AND Status = 'M'";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@tglKeluar", keluar.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@lamaParkir", _lama);
                        cmd.Parameters.AddWithValue("@biayaParkir", _biayaParkir);
                        cmd.Parameters.AddWithValue("@nginap", _nginap);
                        cmd.Parameters.AddWithValue("@biayaNginap", _biayaNginap);
                        cmd.Parameters.AddWithValue("@strukHilang", chkStrukHilang.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@denda", _denda);
                        cmd.Parameters.AddWithValue("@totalBayar", _total);
                        cmd.Parameters.AddWithValue("@cash", cash);
                        cmd.Parameters.AddWithValue("@kembalian", kembalian);
                        cmd.Parameters.AddWithValue("@strukID", txtStrukID.Text);

                        int hasil = cmd.ExecuteNonQuery();

                        LoadData();
                        ResetUI();

                        ShowPesan(hasil > 0
                            ? "Kendaraan berhasil keluar parkiran! Kembalian: " + kembalian.ToString("0")
                            : "Data tidak ditemukan atau kendaraan sudah keluar!", hasil == 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan: " + ex.Message, true);
            }
        }
    }
}
