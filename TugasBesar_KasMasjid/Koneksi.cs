using System.Data.SqlClient;

public class Koneksi
{
    public SqlConnection GetConn()
    {
        string conn =
        "Server=localhost\\SQLEXPRESS01;" +
        "Database=kas_masjid;" +
        "Trusted_Connection=True;";

        return new SqlConnection(conn);
    }
}