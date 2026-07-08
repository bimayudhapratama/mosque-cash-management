using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TugasBesar_KasMasjid
{
    internal class KasKeluar
    {
        Koneksi Konn = new Koneksi();

        public bool Simpan(
            string idPengeluaran,
            DateTime tanggal,
            string penerima,
            string kategori,
            string metodePembayaran,
            decimal nominal,
            string keterangan)
        {
            try
            {
                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    string query = @"INSERT INTO kas_keluar
                                    (
                                        id_pengeluaran,
                                        tgl_pengeluaran,
                                        penerima,
                                        kategori,
                                        metodepembayaran,
                                        nominal,
                                        keterangan
                                    )
                                    VALUES
                                    (
                                        @id_pengeluaran,
                                        @tgl_pengeluaran,
                                        @penerima,
                                        @kategori,
                                        @metodepembayaran,
                                        @nominal,
                                        @keterangan
                                    )";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_pengeluaran", idPengeluaran);
                        cmd.Parameters.AddWithValue("@tgl_pengeluaran", tanggal);
                        cmd.Parameters.AddWithValue("@penerima", penerima);
                        cmd.Parameters.AddWithValue("@kategori", kategori);
                        cmd.Parameters.AddWithValue("@metodepembayaran", metodePembayaran);
                        cmd.Parameters.AddWithValue("@nominal", nominal);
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