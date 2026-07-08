using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TugasBesar_KasMasjid
{
    public partial class DataWarga : UserControl
    {
        Koneksi Konn = new Koneksi();
        public event Action<UserControl> OpenPage;
        //biodata biodataUc;
        public string IdUser { get; set; }

        private bool _isAdmin;

        public DataWarga(bool isAdmin)
        {
            InitializeComponent();

            _isAdmin = isAdmin;
        }

        private void TambahCard(SqlDataReader dr)
        {
            UcCardWarga card = new UcCardWarga();

            //card.Width = flowLayoutPanel1.Width - 30;
            //card.Width = flowLayoutPanel1.ClientSize.Width - 25;
            //card.Height = 220;

            card.SetData(
                dr["nama_lengkap"].ToString(),
                dr["nik"].ToString(),
                dr["jenis_kelamin"].ToString(),
                dr["tempat_lahir"].ToString(),
                Convert.ToDateTime(dr["tanggal_lahir"]),
                dr["pekerjaan"].ToString(),
                dr["no_hp"].ToString(),
                dr["alamat"].ToString(),
                dr["status_pernikahan"].ToString(),
                _isAdmin);


            card.IdUser = card.IdUser = dr["id_user"].ToString();

            card.EditClick += Card_EditClick;
            card.DeleteClick += Card_DeleteClick;

            flowLayoutPanel1.Controls.Add(card);
        }

        private void Card_EditClick(object sender, EventArgs e)
        {
            UcCardWarga card = sender as UcCardWarga;

            if (card == null)
                return;

            biodata uc = new biodata(card.IdUser, true);
            OpenPage(uc);
        }
        private void Card_DeleteClick(object sender, EventArgs e)
        {
            UcCardWarga card = sender as UcCardWarga;

            if (card == null)
                return;

            if (MessageBox.Show(
                "Yakin ingin menghapus data?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM tb_user WHERE id_user = @id",
                        conn);

                    cmd.Parameters.AddWithValue("@id", card.IdUser);

                    cmd.ExecuteNonQuery();
                }

                LoadData();

                MessageBox.Show("Data berhasil dihapus.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus data.\n\n" + ex.Message);
            }
        }

        private void LoadData()
        {
            flowLayoutPanel1.Controls.Clear();

            using (SqlConnection conn = Konn.GetConn())
            {
                conn.Open();

                string query = @"
SELECT
    id_user,
    nama_lengkap,
    nik,
    jenis_kelamin,
    tempat_lahir,
    tanggal_lahir,
    alamat,
    pekerjaan,
    no_hp,
    status_pernikahan
FROM data_warga
ORDER BY nama_lengkap";

                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataReader dr = cmd.ExecuteReader();
int jumlah = 0;

while (dr.Read())
{
    jumlah++;
    TambahCard(dr);
}

            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void DataWarga_Load(object sender, EventArgs e)
        {
            PlaceholderHelper.Set(txtSearch, "Cari Data Warga");

            LoadData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();

                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    string query = @"
        SELECT
    id_user,
    nama_lengkap,
    alamat,
    pekerjaan,
    nik,
    no_hp
FROM data_warga
WHERE
    nama_lengkap LIKE @cari
    OR alamat LIKE @cari
    OR pekerjaan LIKE @cari
    OR nik LIKE @cari
    OR no_hp LIKE @cari
ORDER BY nama_lengkap";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@cari",
                        "%" + txtSearch.Text + "%");

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        TambahCard(dr);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
        }
    }
}
