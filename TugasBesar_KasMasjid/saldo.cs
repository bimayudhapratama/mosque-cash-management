using System;
using System.Data.SqlClient;

internal class Saldo
{
    Koneksi Konn = new Koneksi();

    public decimal SaldoSekarang { get; private set; }
    public decimal SaldoRekening { get; private set; }
    public decimal SaldoTunai { get; private set; }

    public Saldo()
    {
        HitungSaldo();
    }
    public void HitungSaldo()
    {
        using (SqlConnection conn = Konn.GetConn())
        {
            conn.Open();

            string query = @"
SELECT
ISNULL((SELECT SUM(nominal) FROM kas_masuk),0)
-
ISNULL((SELECT SUM(nominal) FROM kas_keluar),0)
AS saldo_sekarang,

ISNULL((
SELECT SUM(nominal)
FROM kas_masuk
WHERE metodepembayaran IN('Transfer','QRIS')
),0)
-
ISNULL((
SELECT SUM(nominal)
FROM kas_keluar
WHERE metodepembayaran IN('Transfer','QRIS')
),0)
AS saldo_rekening,

ISNULL((
SELECT SUM(nominal)
FROM kas_masuk
WHERE metodepembayaran='Tunai'
),0)
-
ISNULL((
SELECT SUM(nominal)
FROM kas_keluar
WHERE metodepembayaran='Tunai'
),0)
AS saldo_tunai";

            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                SaldoSekarang = Convert.ToDecimal(dr["saldo_sekarang"]);
                SaldoRekening = Convert.ToDecimal(dr["saldo_rekening"]);
                SaldoTunai = Convert.ToDecimal(dr["saldo_tunai"]);
            }

            dr.Close();
        }
    }
}