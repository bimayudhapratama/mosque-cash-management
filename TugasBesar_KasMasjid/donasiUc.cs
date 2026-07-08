using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TugasBesar_KasMasjid
{
    public partial class donasiUc : UserControl
    {
        private readonly string _idUser;
        private Koneksi Konn = new Koneksi();


        public donasiUc(string idUser)
        {
            InitializeComponent();

            _idUser = idUser;
        }

        private string GenerateIdPemasukan()
        {

            return "DONASIQU" + DateTime.Now.ToString("yyMMddHHmmss");
        }

        private string GetNamaUser()
        {
            using (SqlConnection conn = Konn.GetConn())
            {
                conn.Open();

                string query = @"
SELECT nama_lengkap
FROM data_warga
WHERE id_user=@id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", _idUser);

                object hasil = cmd.ExecuteScalar();

                if (hasil != null)
                    return hasil.ToString();

                return "Hamba Allah";
            }
        }

        private void scan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Fitur scan QR code belum tersedia. Silakan masukkan nominal donasi secara manual.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void bankopsi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (bankopsi.SelectedItem == null)
                return;
        }

        private void batal_Click(object sender, EventArgs e)
        {

        }

        private void SimpanKasMasuk(
    string idPemasukan,
    decimal nominalDonasi,
    string namaDonatur,
    string bank)
        {
            using (SqlConnection conn = Konn.GetConn())
            {
                conn.Open();

                string query = @"
INSERT INTO kas_masuk
(
    id_pemasukan,
    tgl_pemasukan,
    kategori,
    sumberdana,
    nominal,
    metodepembayaran,
    keterangan,
    bank
)
VALUES
(
    @id,
    @tgl,
    @kategori,
    @sumber,
    @nominal,
    @metode,
    @keterangan,
    @bank
)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", idPemasukan);
                cmd.Parameters.AddWithValue("@tgl", DateTime.Now);

                cmd.Parameters.AddWithValue("@kategori", "Donasi");
                cmd.Parameters.AddWithValue("@sumber", "Donatur Umum");
                cmd.Parameters.AddWithValue("@metode", "Transfer");

                cmd.Parameters.AddWithValue("@nominal", nominalDonasi);

                cmd.Parameters.AddWithValue("@keterangan",
                    "Donasi dari sdr/i " + namaDonatur);

                cmd.Parameters.AddWithValue("@bank", bank);

                cmd.ExecuteNonQuery();
            }
        }

        private void ResetForm()
        {
            nominal.Clear();
            anonim.Checked = false;
            bankopsi.SelectedIndex = -1;
        }

        private void Kirim_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(nominal.Text, out decimal nominalDonasi))
                {
                    MessageBox.Show("Masukkan nominal donasi yang valid.");
                    nominal.Focus();
                    return;
                }

                if (nominalDonasi <= 0)
                {
                    MessageBox.Show("Nominal donasi harus lebih dari 0.");
                    nominal.Focus();
                    return;
                }

                if (bankopsi.SelectedIndex == -1)
                {
                    MessageBox.Show("Pilih bank tujuan.");
                    bankopsi.Focus();
                    return;
                }


                string nama = GetNamaUser();
                string bank = bankopsi.Text;
                string norek = "";
                string atasnama = "DKM Masjid Al-Hidayah";



                if (anonim.Checked)
                    nama = "Hamba Allah";

                if (anonim.Checked)
                    nama = "Hamba Allah";

                switch (bank)
                {
                    case "BRI":
                        norek = "7123456789";
                        break;
                    case "BNI":
                        norek = "823982123";
                        break;
                    case "Mandiri":
                        norek = "45231231234";
                        break;
                    case "BCA":
                        norek = "2341332423";
                        break;
                }

                string idPemasukan = GenerateIdPemasukan();

                pembayaran frm = new pembayaran(
                    idPemasukan,
                    nominalDonasi,
                    bank,
                    norek,
                    atasnama);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    SimpanKasMasuk(
                        idPemasukan,
                        nominalDonasi,
                        nama,
                        bank);

                    MessageBox.Show(
                        "Terima kasih atas donasi Anda.\nSemoga menjadi amal jariyah.",
                        "Donasi Berhasil",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ResetForm();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void donasiq_load(object sender, EventArgs e)
        {
            PlaceholderHelper.Set(nominal, "Masukkan nominal donasi");
            bankopsi.SelectedIndex = -1;
            bankopsi.Text = "Pilih Bank Tujuan";
        }
    } 
}
