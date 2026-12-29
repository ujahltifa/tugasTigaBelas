using System;
using MySqlConnector;

namespace tugasTigaBelas.Model
{
    public class Koneksi
    {
        // Sesuaikan Uid, Pwd, atau Port dengan MySQL di komputer Anda
        private readonly string connectionString =
            "Server=localhost;Port=3306;Database=db_perpustakaan;Uid=root;Pwd=;";

        // Mengembalikan koneksi yang sudah terbuka
        public MySqlConnection GetConn()
        {
            MySqlConnection conn = null;
            try
            {
                conn = new MySqlConnection(connectionString);
                conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                if (conn != null) conn.Dispose();
                throw new Exception("Koneksi ke database gagal: " + ex.Message, ex);
            }
        }
    }
}
