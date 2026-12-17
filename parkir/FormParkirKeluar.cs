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
        DateTime _tglMasuk;
        decimal _rate = 1;
        decimal _feePerJam = 0;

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
            _rate = 1;
            _feePerJam = 0;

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

                            _tglMasuk = Convert.ToDateTime(reader["TglMasuk"]);
                            _rate = reader["RateParkir"] == DBNull.Value ? 1m : Convert.ToDecimal(reader["RateParkir"]);
                            _feePerJam = reader["FeePerJam"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["FeePerJam"]);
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
                HitungBiaya(DateTime.Now);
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
                HitungBiaya(sekarang);
        }

        private void HitungBiaya(DateTime keluar)
        {
            if (!_siap) return;

            double jamTotal = (keluar - _tglMasuk).TotalHours;
            _lama = Math.Max(1, (int)Math.Floor(jamTotal));

            _biayaParkir = _lama * _feePerJam * _rate;

            _nginap = _lama / 24;
            _biayaNginap = _nginap * (decimal)GlobalVar.biayaMenginap;

            _denda = chkStrukHilang.Checked ? (decimal)GlobalVar.strukHilang : 0m;

            _total = (_nginap > 0 ? _biayaNginap : _biayaParkir) + _denda;

            txtLamaParkir.Text = _lama.ToString();
            txtBiayaParkir.Text = _biayaParkir.ToString("0");
            txtLamaInap.Text = _nginap.ToString();
            txtBiayaInap.Text = _biayaNginap.ToString("0");
            txtStrukHilang.Text = _denda.ToString("0");
            txtTotal.Text = _total.ToString("0");

            HitungKembalian();
        }

        private void HitungKembalian()
        {
            decimal.TryParse(txtCash.Text, out decimal cash);
            txtKembalian.Text = (cash - _total).ToString("0");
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

                        _tglMasuk = Convert.ToDateTime(reader["TglMasuk"]);
                        _rate = reader["RateParkir"] == DBNull.Value ? 1m : Convert.ToDecimal(reader["RateParkir"]);
                        _feePerJam = reader["FeePerJam"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["FeePerJam"]);
                    }
                }

                _siap = true;
                btnKeluar.Enabled = true;
                HitungBiaya(DateTime.Now);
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
            HitungBiaya(DateTime.Now);
        }

        private void txtCash_TextChanged(object sender, EventArgs e)
        {
            HitungKembalian();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            if (!_siap)
            {
                ShowPesan("Load data parkir dulu (Nomor Struk / No Polisi).", true);
                return;
            }

            DateTime keluar = DateTime.Now;
            HitungBiaya(keluar);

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
