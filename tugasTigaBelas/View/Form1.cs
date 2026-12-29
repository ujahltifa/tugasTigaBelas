using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using MySqlConnector;
using tugasTigaBelas.Controller;

namespace tugasTigaBelas.View
{
    public partial class Form1 : Form
    {
        private readonly BukuController controller = new BukuController();
        private readonly CultureInfo budaya = new CultureInfo("id-ID");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MuatData();
        }

        private void btnUjiKoneksi_Click(object sender, EventArgs e)
        {
            try
            {
                controller.UjiKoneksi();
                lblStatus.Text = "Status: Koneksi database berhasil.";
                Info("Koneksi ke db_perpustakaan berhasil!");
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Status: Koneksi gagal.";
                Galat(ex.Message);
            }
        }

        private void btnSegarkan_Click(object sender, EventArgs e)
        {
            KosongkanForm();
            MuatData();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtKodeBuku.ReadOnly)
            {
                Peringatan("Data ini sudah tersimpan. Klik 'Bersihkan Form' untuk menambah buku baru.");
                return;
            }

            int tahun, stok;
            if (!ValidasiInput(out tahun, out stok)) return;

            try
            {
                controller.TambahBuku(txtKodeBuku.Text.Trim(), txtJudulBuku.Text.Trim(),
                    tahun, txtPengarang.Text.Trim(), stok, txtKategori.Text.Trim());
                Info("Data buku berhasil disimpan.");
                KosongkanForm();
                MuatData();
            }
            catch (Exception ex)
            {
                MySqlException sqlEx = ex as MySqlException;
                if (sqlEx != null && sqlEx.Number == 1062)
                    Peringatan("Kode Buku sudah dipakai (mungkin oleh data yang sudah dihapus). Gunakan kode lain.");
                else
                    Galat("Gagal menyimpan: " + ex.Message);
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (!txtKodeBuku.ReadOnly)
            {
                Peringatan("Klik dulu baris pada tabel yang akan diubah.");
                return;
            }

            int tahun, stok;
            if (!ValidasiInput(out tahun, out stok)) return;

            try
            {
                int hasil = controller.UpdateBuku(txtKodeBuku.Text, txtJudulBuku.Text.Trim(),
                    tahun, txtPengarang.Text.Trim(), stok, txtKategori.Text.Trim());

                if (hasil > 0) Info("Data buku berhasil diubah.");
                else Peringatan("Data tidak ditemukan.");

                KosongkanForm();
                MuatData();
            }
            catch (Exception ex)
            {
                Galat("Gagal mengubah: " + ex.Message);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (!txtKodeBuku.ReadOnly)
            {
                Peringatan("Klik dulu baris pada tabel yang akan dihapus.");
                return;
            }

            DialogResult jawaban = MessageBox.Show(
                "Yakin ingin menghapus buku " + txtKodeBuku.Text + "?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (jawaban != DialogResult.Yes) return;

            try
            {
                int hasil = controller.HapusBuku(txtKodeBuku.Text);

                if (hasil > 0) Info("Data buku berhasil dihapus.");
                else Peringatan("Data tidak ditemukan.");

                KosongkanForm();
                MuatData();
            }
            catch (Exception ex)
            {
                Galat("Gagal menghapus: " + ex.Message);
            }
        }

        private void btnBersihkan_Click(object sender, EventArgs e)
        {
            KosongkanForm();
        }

        private void dgvBuku_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow baris = dgvBuku.Rows[e.RowIndex];
            txtKodeBuku.Text = Convert.ToString(baris.Cells["KodeBuku"].Value);
            txtJudulBuku.Text = Convert.ToString(baris.Cells["JudulBuku"].Value);
            txtTahunTerbit.Text = Convert.ToString(baris.Cells["TahunTerbit"].Value);
            txtPengarang.Text = Convert.ToString(baris.Cells["Pengarang"].Value);
            txtStokBuku.Text = Convert.ToString(baris.Cells["StokBuku"].Value);
            txtKategori.Text = Convert.ToString(baris.Cells["Kategori"].Value);

            txtKodeBuku.ReadOnly = true; // kunci Primary Key
        }

        private void MuatData()
        {
            try
            {
                DataTable tabel = controller.TampilBuku();
                dgvBuku.DataSource = tabel;

                dgvBuku.Columns["TahunTerbit"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvBuku.Columns["StokBuku"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBuku.ClearSelection();

                lblStatus.Text = "Status: " + tabel.Rows.Count + " baris data buku dimuat.";
            }
            catch (Exception ex)
            {
                dgvBuku.DataSource = null;
                lblStatus.Text = "Status: Gagal memuat data.";
                Galat(ex.Message);
            }
        }

        private void KosongkanForm()
        {
            txtKodeBuku.Clear();
            txtJudulBuku.Clear();
            txtTahunTerbit.Clear();
            txtPengarang.Clear();
            txtStokBuku.Clear();
            txtKategori.Clear();

            txtKodeBuku.ReadOnly = false; // buka kunci
            dgvBuku.ClearSelection();
            txtKodeBuku.Focus();
        }

        // Validasi kolom kosong dan format angka
        private bool ValidasiInput(out int tahun, out int stok)
        {
            tahun = 0;
            stok = 0;

            TextBox[] semua = { txtKodeBuku, txtJudulBuku, txtTahunTerbit, txtPengarang, txtStokBuku, txtKategori };
            foreach (TextBox kotak in semua)
            {
                if (string.IsNullOrWhiteSpace(kotak.Text))
                {
                    Peringatan("Semua kolom wajib diisi.");
                    kotak.Focus();
                    return false;
                }
            }

            try
            {
                tahun = int.Parse(txtTahunTerbit.Text.Trim(), NumberStyles.None, budaya);
                stok = int.Parse(txtStokBuku.Text.Trim(), NumberStyles.None, budaya);
            }
            catch (FormatException)
            {
                Peringatan("Tahun Terbit dan Stok Buku harus angka bulat.");
                return false;
            }
            catch (OverflowException)
            {
                Peringatan("Angka yang dimasukkan terlalu besar.");
                return false;
            }

            return true;
        }

        private void Info(string pesan)
        {
            MessageBox.Show(pesan, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Peringatan(string pesan)
        {
            MessageBox.Show(pesan, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Galat(string pesan)
        {
            MessageBox.Show(pesan, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
