using System;
using System.Data;
using System.Data.SqlClient;

namespace TugasBesar_KasMasjid
{
    class LaporanHelper
    {
        Koneksi Konn = new Koneksi();


        public DataTable CariTransaksi(string keyword)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = Konn.GetConn())
            {
                conn.Open();

                string query;

                // Bulan sekarang
                if (keyword.Trim().Equals("bulan sekarang", StringComparison.OrdinalIgnoreCase))
                {
                    query = @"
            SELECT
                id_pemasukan AS id_transaksi,
                tgl_pemasukan AS tanggal,
                'Kas Masuk' AS jenis,
                kategori,
                sumberdana AS pihak,
                metodepembayaran,
                nominal,
                keterangan
            FROM kas_masuk
            WHERE MONTH(tgl_pemasukan) = MONTH(GETDATE())
              AND YEAR(tgl_pemasukan) = YEAR(GETDATE())

            UNION ALL

            SELECT
                id_pengeluaran,
                tgl_pengeluaran,
                'Kas Keluar',
                kategori,
                penerima,
                metodepembayaran,
                nominal,
                keterangan
            FROM kas_keluar
            WHERE MONTH(tgl_pengeluaran) = MONTH(GETDATE())
              AND YEAR(tgl_pengeluaran) = YEAR(GETDATE())

            ORDER BY tanggal DESC";
                }
                // Tahun sekarang
                else if (keyword.Trim().Equals("tahun sekarang", StringComparison.OrdinalIgnoreCase))
                {
                    query = @"
            SELECT
                id_pemasukan AS id_transaksi,
                tgl_pemasukan AS tanggal,
                'Kas Masuk' AS jenis,
                kategori,
                sumberdana AS pihak,
                metodepembayaran,
                nominal,
                keterangan
            FROM kas_masuk
            WHERE YEAR(tgl_pemasukan) = YEAR(GETDATE())

            UNION ALL

            SELECT
                id_pengeluaran,
                tgl_pengeluaran,
                'Kas Keluar',
                kategori,
                penerima,
                metodepembayaran,
                nominal,
                keterangan
            FROM kas_keluar
            WHERE YEAR(tgl_pengeluaran) = YEAR(GETDATE())

            ORDER BY tanggal DESC";
                }
                // Pencarian biasa
                else
                {
                    query = @"
            SELECT
                id_pemasukan AS id_transaksi,
                tgl_pemasukan AS tanggal,
                'Kas Masuk' AS jenis,
                kategori,
                sumberdana AS pihak,
                metodepembayaran,
                nominal,
                keterangan
            FROM kas_masuk

            WHERE
                id_pemasukan LIKE @cari
                OR kategori LIKE @cari
                OR sumberdana LIKE @cari
                OR metodepembayaran LIKE @cari
                OR keterangan LIKE @cari
                OR CONVERT(VARCHAR, tgl_pemasukan, 23) LIKE @cari
                OR CAST(nominal AS VARCHAR) LIKE @cari

            UNION ALL

            SELECT
                id_pengeluaran,
                tgl_pengeluaran,
                'Kas Keluar',
                kategori,
                penerima,
                metodepembayaran,
                nominal,
                keterangan
            FROM kas_keluar

            WHERE
                id_pengeluaran LIKE @cari
                OR kategori LIKE @cari
                OR penerima LIKE @cari
                OR metodepembayaran LIKE @cari
                OR keterangan LIKE @cari
                OR CONVERT(VARCHAR, tgl_pengeluaran, 23) LIKE @cari
                OR CAST(nominal AS VARCHAR) LIKE @cari

            ORDER BY tanggal DESC";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                // Parameter hanya diperlukan untuk pencarian biasa
                if (!keyword.Trim().Equals("bulan sekarang", StringComparison.OrdinalIgnoreCase) &&
                    !keyword.Trim().Equals("tahun sekarang", StringComparison.OrdinalIgnoreCase))
                {
                    da.SelectCommand.Parameters.AddWithValue("@cari", "%" + keyword + "%");
                }

                da.Fill(dt);
            }

            return dt;
        }
        public DataTable LoadData()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = Konn.GetConn())
            {
                conn.Open();

                string query = @"
        SELECT
            id_pemasukan AS id_transaksi,
            tgl_pemasukan AS tanggal,
            'Kas Masuk' AS jenis,
            kategori,
            sumberdana AS pihak,
            metodepembayaran,
            nominal,
            keterangan
        FROM kas_masuk

        UNION ALL

        SELECT
            id_pengeluaran,
            tgl_pengeluaran,
            'Kas Keluar',
            kategori,
            penerima,
            metodepembayaran,
            nominal,
            keterangan
        FROM kas_keluar

        ORDER BY tanggal DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }

            return dt;
        }
    }
}