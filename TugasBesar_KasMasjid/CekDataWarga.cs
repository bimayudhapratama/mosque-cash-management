using System.Data.SqlClient;
using System.Windows.Forms;

namespace TugasBesar_KasMasjid
{
    internal class CekDataWarga
    {
        private readonly Koneksi Konn = new Koneksi();

        public bool SudahIsiBiodata(string idUser)
        {
            using (SqlConnection conn = Konn.GetConn())
            {
                conn.Open();

                string query = "SELECT 1 FROM data_warga WHERE id_user = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idUser);

                    SqlDataReader dr = cmd.ExecuteReader();

                    return dr.Read();
                }
            }
        }
    }
}