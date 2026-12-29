using System.Data;
using MySqlConnector;
using tugasTigaBelas.Model;

namespace tugasTigaBelas.Controller
{
    public class BukuController : Koneksi
    {
        // Uji koneksi (melempar Exception bila gagal)
        public void UjiKoneksi()
        {
            using (MySqlConnection conn = GetConn())
            {
            }
        }

        // READ
        public DataTable TampilBuku()
        {
            const string sql = "SELECT KodeBuku, JudulBuku, Pengarang, Kategori, TahunTerbit, StokBuku " +
                               "FROM tb_buku WHERE IsDeleted = 0 ORDER BY KodeBuku";

            using (MySqlConnection conn = GetConn())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                DataTable tabel = new DataTable();
                tabel.Load(reader);
                return tabel;
            }
        }

        // CREATE
        public int TambahBuku(string kode, string judul, int tahun, string pengarang, int stok, string kategori)
        {
            const string sql = "INSERT INTO tb_buku (KodeBuku, JudulBuku, TahunTerbit, Pengarang, StokBuku, Kategori) " +
                               "VALUES (@Kode, @Judul, @Tahun, @Pengarang, @Stok, @Kategori)";

            return Jalankan(sql, kode, judul, tahun, pengarang, stok, kategori);
        }

        // UPDATE
        public int UpdateBuku(string kode, string judul, int tahun, string pengarang, int stok, string kategori)
        {
            const string sql = "UPDATE tb_buku SET JudulBuku=@Judul, TahunTerbit=@Tahun, Pengarang=@Pengarang, " +
                               "StokBuku=@Stok, Kategori=@Kategori, UpdatedAt=NOW() " +
                               "WHERE KodeBuku=@Kode AND IsDeleted = 0";

            return Jalankan(sql, kode, judul, tahun, pengarang, stok, kategori);
        }

        // SOFT DELETE: data hanya ditandai, tidak dihapus dari tabel
        public int HapusBuku(string kode)
        {
            const string sql = "UPDATE tb_buku SET IsDeleted = 1, DeletedAt = NOW() " +
                               "WHERE KodeBuku=@Kode AND IsDeleted = 0";

            using (MySqlConnection conn = GetConn())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Kode", kode);
                return cmd.ExecuteNonQuery();
            }
        }

        private int Jalankan(string sql, string kode, string judul, int tahun, string pengarang, int stok, string kategori)
        {
            using (MySqlConnection conn = GetConn())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Kode", kode);
                cmd.Parameters.AddWithValue("@Judul", judul);
                cmd.Parameters.AddWithValue("@Tahun", tahun);
                cmd.Parameters.AddWithValue("@Pengarang", pengarang);
                cmd.Parameters.AddWithValue("@Stok", stok);
                cmd.Parameters.AddWithValue("@Kategori", kategori);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
