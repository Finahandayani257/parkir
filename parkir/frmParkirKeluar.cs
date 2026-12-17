using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySqlConnector;
using static parkir.Program;

namespace parkir
{
    public partial class frmParkirKeluar : Form
    {
        string connString = GlobalVar.connString;

        // ---- Tarif (sesuaikan dengan aturan parkir) ----
        const decimal TarifNginapPerHari = 150000m;   // contoh: 6 hari = 900000
        const decimal DendaStrukHilang = 50000m;
        const string FormatTgl = "dd/MM/yyyy HH:mm:ss";

        // Data parkir yang sedang di-load
        bool _siap = false;
        DateTime _tglMasuk;
        decimal _feePerJam;

        // Hasil perhitungan terakhir
        int _lama;
        decimal _biayaParkir;
        int _nginap;
        decimal _biayaNginap;
        decimal _denda;
        decimal _total;

        public frmParkirKeluar()
        {
            InitializeComponent();
        }

        // ---------------------------------------------------------------
        // Data & pesan
        // ---------------------------------------------------------------
        private void LoadData()
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    // Hanya kendaraan yang belum keluar
                    string query = @"SELECT NoStruk, TglMasuk, NoPolisi
                                     FROM parkir
                                     WHERE TglKeluar IS NULL
                                     ORDER BY TglMasuk DESC";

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

        private string TglKeText(DateTime tgl)
        {
            return tgl.ToString(FormatTgl, CultureInfo.InvariantCulture);
        }

        // ---------------------------------------------------------------
        // Perhitungan biaya
        // ---------------------------------------------------------------
        private void HitungBiaya(DateTime keluar)
        {
            if (!_siap) return;

            // Lama parkir: jam penuh, minimal 1 jam
            double jamTotal = (keluar - _tglMasuk).TotalHours;
            _lama = Math.Max(1, (int)Math.Floor(jamTotal));

            _biayaParkir = _lama * _feePerJam;

            // Nginap: tiap 24 jam = 1 hari
            _nginap = _lama / 24;
            _biayaNginap = _nginap * TarifNginapPerHari;

            _denda = chkStrukHilang.Checked ? DendaStrukHilang : 0m;

            // Kalau nginap, yang ditagih tarif nginap (bukan per jam)
            _total = (_nginap > 0 ? _biayaNginap : _biayaParkir) + _denda;

            txtTglKeluar.Text = TglKeText(keluar);
            txtLamaParkir.Text = _lama.ToString();
            txtBiayaParkir.Text = _biayaParkir.ToString("0");
            txtNginap.Text = _nginap.ToString();
            txtBiayaNginap.Text = _biayaNginap.ToString("0");
            txtDenda.Text = _denda.ToString("0");
            txtTotal.Text = _total.ToString("0");

            HitungKembalian();
        }

        private void HitungKembalian()
        {
            decimal.TryParse(txtCash.Text, out decimal cash);
            txtKembalian.Text = (cash - _total).ToString("0");
        }

        // Jam berjalan: Tanggal Keluar dan biaya ikut update tiap detik
        private void timer2_Tick(object sender, EventArgs e)
        {
            HitungBiaya(DateTime.Now);
        }

        // ---------------------------------------------------------------
        // Reset
        // ---------------------------------------------------------------
        private void ResetUI()
        {
            timer2.Stop();
            _siap = false;
            _lama = 0;
            _biayaParkir = 0;
            _nginap = 0;
            _biayaNginap = 0;
            _denda = 0;
            _total = 0;
            _feePerJam = 0;

            txtNoStruk.Clear();
            txtNoPolisi.Clear();
            txtTglMasuk.Clear();
            txtMemberID.Clear();
            txtRateParkir.Text = "0";
            txtFeePerJam.Text = "0";
            txtTglKeluar.Clear();
            txtLamaParkir.Text = "0";
            txtBiayaParkir.Text = "0";
            chkStrukHilang.Checked = false;
            txtDenda.Text = "0";
            txtTotal.Text = "0";
            txtCash.Text = "0";
            txtKembalian.Text = "0";
            txtNginap.Text = "0";
            txtBiayaNginap.Text = "0";

            btnKeluar.Enabled = false;
            txtNoStruk.Focus();
        }

        private void frmParkirKeluar_Load(object sender, EventArgs e)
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

        // ---------------------------------------------------------------
        // Load data parkir (by Nomor Struk / No Polisi / double-click grid)
        // ---------------------------------------------------------------
        private void LoadParkir(string kondisi, string nilai)
        {
            // 'kondisi' selalu teks tetap dari kode ini, nilai dikirim sebagai parameter
            string sql = @"SELECT NoStruk, NoPolisi, TglMasuk, MemberID, RateParkir, FeePerJam
                           FROM parkir
                           WHERE " + kondisi + @" AND TglKeluar IS NULL
                           ORDER BY TglMasuk DESC
                           LIMIT 1";

            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Nilai", nilai);
                    conn.Open();

                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read())
                        {
                            ShowPesan("Data parkir tidak ditemukan atau kendaraan sudah keluar.", true);
                            return;
                        }

                        txtNoStruk.Text = r["NoStruk"].ToString();
                        txtNoPolisi.Text = r["NoPolisi"].ToString();
                        txtMemberID.Text = r["MemberID"].ToString();
                        txtRateParkir.Text = r["RateParkir"].ToString();

                        _tglMasuk = Convert.ToDateTime(r["TglMasuk"]);
                        txtTglMasuk.Text = TglKeText(_tglMasuk);

                        _feePerJam = r["FeePerJam"] == DBNull.Value ? 0m : Convert.ToDecimal(r["FeePerJam"]);
                        txtFeePerJam.Text = _feePerJam.ToString("0");
                    }
                }

                _siap = true;
                btnKeluar.Enabled = true;
                HitungBiaya(DateTime.Now);
                timer2.Start();
                txtCash.Focus();
                txtCash.SelectAll();

                ShowPesan("Load No Struk : " + txtNoStruk.Text);
            }
            catch (Exception ex)
            {
                ShowPesan("Terjadi kesalahan: " + ex.Message, true);
            }
        }

        private void btnLoadStruk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNoStruk.Text))
            {
                ShowPesan("Isi Nomor Struk dulu.", true);
                return;
            }
            LoadParkir("NoStruk = @Nilai", txtNoStruk.Text.Trim());
        }

        private void btnLoadPolisi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNoPolisi.Text))
            {
                ShowPesan("Isi No Polisi dulu.", true);
                return;
            }
            LoadParkir("NoPolisi = @Nilai", txtNoPolisi.Text.Trim());
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string noStruk = Convert.ToString(dgv.Rows[e.RowIndex].Cells["NoStruk"].Value);

                if (!string.IsNullOrEmpty(noStruk))
                {
                    LoadParkir("NoStruk = @Nilai", noStruk);
                }
            }
        }

        // ---------------------------------------------------------------
        // Input pembayaran
        // ---------------------------------------------------------------
        private void chkStrukHilang_CheckedChanged(object sender, EventArgs e)
        {
            HitungBiaya(DateTime.Now);
        }

        private void txtCash_TextChanged(object sender, EventArgs e)
        {
            HitungKembalian();
        }

        // ---------------------------------------------------------------
        // Keluar Parkir
        // ---------------------------------------------------------------
        private void btnKeluar_Click(object sender, EventArgs e)
        {
            if (!_siap)
            {
                ShowPesan("Load data parkir dulu (Nomor Struk / No Polisi).", true);
                return;
            }

            // Berhenti di waktu klik -> itu Tanggal Keluar
            timer2.Stop();
            DateTime keluar = DateTime.Now;
            HitungBiaya(keluar);

            decimal.TryParse(txtCash.Text, out decimal cash);
            if (cash < _total)
            {
                timer2.Start();
                ShowPesan("Cash kurang dari Total Biaya Parkir!", true);
                return;
            }

            decimal kembalian = cash - _total;

            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    string sql = @"
                        UPDATE parkir SET
                            TglKeluar   = @TglKeluar,
                            LamaParkir  = @LamaParkir,
                            BiayaParkir = @BiayaParkir,
                            Nginap      = @Nginap,
                            BiayaNginap = @BiayaNginap,
                            StrukHilang = @StrukHilang,
                            Denda       = @Denda,
                            TotalBayar  = @TotalBayar,
                            Cash        = @Cash,
                            Kembalian   = @Kembalian
                        WHERE NoStruk = @NoStruk AND TglKeluar IS NULL";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TglKeluar", keluar);
                        cmd.Parameters.AddWithValue("@LamaParkir", _lama);
                        cmd.Parameters.AddWithValue("@BiayaParkir", _biayaParkir);
                        cmd.Parameters.AddWithValue("@Nginap", _nginap);
                        cmd.Parameters.AddWithValue("@BiayaNginap", _biayaNginap);
                        cmd.Parameters.AddWithValue("@StrukHilang", chkStrukHilang.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@Denda", _denda);
                        cmd.Parameters.AddWithValue("@TotalBayar", _total);
                        cmd.Parameters.AddWithValue("@Cash", cash);
                        cmd.Parameters.AddWithValue("@Kembalian", kembalian);
                        cmd.Parameters.AddWithValue("@NoStruk", txtNoStruk.Text);

                        conn.Open();

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            ShowPesan("Data tidak ditemukan atau kendaraan sudah keluar.", true);
                            LoadData();
                            ResetUI();
                            return;
                        }
                    }
                }

                string pesan = "Kendaraan keluar. Kembalian: " + kembalian.ToString("0");

                LoadData();
                ResetUI();
                ShowPesan(pesan);
            }
            catch (Exception ex)
            {
                timer2.Start();     // gagal simpan -> jam lanjut
                ShowPesan("Terjadi kesalahan: " + ex.Message, true);
            }
        }
    }
}
