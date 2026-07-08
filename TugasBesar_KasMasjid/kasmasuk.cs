using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TugasBesar_KasMasjid
{
    internal class KasMasuk
    {
        Koneksi Konn = new Koneksi();

        public bool Simpan(
            string idPemasukan,
            DateTime tanggal,
            string kategori,
            string sumberDana,
            decimal nominal,
            string metodePembayaran,
            string keterangan)
        {
            try
            {
                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    string query = @"INSERT INTO kas_masuk
                                    (
                                        id_pemasukan,
                                        tgl_pemasukan,
                                        kategori,
                                        sumberdana,
                                        nominal,
                                        metodepembayaran,
                                        keterangan
                                    )
                                    VALUES
                                    (
                                        @id_pemasukan,
                                        @tgl_pemasukan,
                                        @kategori,
                                        @sumberdana,
                                        @nominal,
                                        @metodepembayaran,
                                        @keterangan
                                    )";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_pemasukan", idPemasukan);
                        cmd.Parameters.AddWithValue("@tgl_pemasukan", tanggal);
                        cmd.Parameters.AddWithValue("@kategori", kategori);
                        cmd.Parameters.AddWithValue("@sumberdana", sumberDana);
                        cmd.Parameters.AddWithValue("@nominal", nominal);
                        cmd.Parameters.AddWithValue("@metodepembayaran", metodePembayaran);
                        cmd.Parameters.AddWithValue("@keterangan", keterangan);

                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }
    }
}