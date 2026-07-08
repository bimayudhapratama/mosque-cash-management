using System;
using System.Data;
using System.Data.SqlClient;

namespace TugasBesar_KasMasjid
{
    internal class KasRepository
    {
        private Koneksi konn = new Koneksi();

        // ============================
        // Menampilkan seluruh transaksi
        // ============================
        public DataTable GetSemuaTransaksi()
        {
            using (SqlConnection conn = konn.GetConn())
            {
                conn.Open();

                string sql = @"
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

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        // ============================
        // Pencarian transaksi
        // ============================
        public DataTable CariTransaksi(string keyword)
        {
            using (SqlConnection conn = konn.GetConn())
            {
                conn.Open();

                string sql = @"
SELECT *
FROM
(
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
) AS transaksi

WHERE
      id_transaksi LIKE @keyword
   OR jenis LIKE @keyword
   OR kategori LIKE @keyword
   OR pihak LIKE @keyword
   OR metodepembayaran LIKE @keyword
   OR keterangan LIKE @keyword

ORDER BY tanggal DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@keyword",
                    "%" + keyword + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }

        // ============================
        // Grafik Bulanan
        // ============================
        public DataTable GrafikBulanan()
        {
            using (SqlConnection conn = konn.GetConn())
            {
                conn.Open();

                string sql = @"
WITH Bulan AS
(
    SELECT 1 AS no,'Jan' AS bulan
    UNION ALL SELECT 2,'Feb'
    UNION ALL SELECT 3,'Mar'
    UNION ALL SELECT 4,'Apr'
    UNION ALL SELECT 5,'Mei'
    UNION ALL SELECT 6,'Jun'
    UNION ALL SELECT 7,'Jul'
    UNION ALL SELECT 8,'Ags'
    UNION ALL SELECT 9,'Sep'
    UNION ALL SELECT 10,'Okt'
    UNION ALL SELECT 11,'Nov'
    UNION ALL SELECT 12,'Des'
),

KasMasuk AS
(
    SELECT
        MONTH(tgl_pemasukan) AS bulan,
        SUM(nominal) AS total
    FROM kas_masuk
    GROUP BY MONTH(tgl_pemasukan)
)

SELECT
    b.bulan,
    ISNULL(k.total,0) AS total
FROM Bulan b
LEFT JOIN KasMasuk k
ON b.no = k.bulan
ORDER BY b.no";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}