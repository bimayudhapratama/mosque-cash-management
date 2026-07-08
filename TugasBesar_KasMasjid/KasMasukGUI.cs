using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TugasBesar_KasMasjid
{
    public partial class KasMasukGUI : UserControl
    {
        private KasMasuk kasMasuk = new KasMasuk();

        public KasMasukGUI()
        {
            InitializeComponent();
            ResetForm();
        }

        private void ResetForm()
        {
            id_pemasukan.Text =
                "IN" + DateTime.Now.ToString("yyMMddHHmmss");
            tgl_pemasukan.Text = DateTime.Now.ToString("yyyy-MM-dd");
            kategori.SelectedIndex = -1;
            sumberdana.SelectedIndex = -1;
            metodepembayaran.SelectedIndex = -1;
            nominal.Clear();
            keterangan.Text = "";
            kategori.Focus();
        }

        private void simpanpemasukan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(id_pemasukan.Text) ||
                kategori.SelectedIndex == -1 ||
                sumberdana.SelectedIndex == -1 ||
                metodepembayaran.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(nominal.Text))
            {
                MessageBox.Show(
                    "Silakan lengkapi semua data!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string isiKeterangan = keterangan.Text;

            if (isiKeterangan == "Masukkan keterangan...")
                isiKeterangan = "";

            if (!decimal.TryParse(nominal.Text, out decimal nominalMasuk))
            {
                MessageBox.Show(
                    "Nominal tidak valid.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                nominal.Focus();
                return;
            }

            if (nominalMasuk <= 0)
            {
                MessageBox.Show(
                    "Nominal harus lebih dari 0.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                nominal.Focus();
                return;
            }

            bool berhasil = kasMasuk.Simpan(
                id_pemasukan.Text.Trim(),
                DateTime.Parse(tgl_pemasukan.Text),
                kategori.Text,
                sumberdana.Text,
                nominalMasuk,
                metodepembayaran.Text,
                isiKeterangan);

            if (berhasil)
            {
                MessageBox.Show(
                    "Data pemasukan berhasil disimpan.",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ResetForm();
            }
        }

        private void batal_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void KasMasukGUI_Load(object sender, EventArgs e)
        {
            // ID Otomatis
            id_pemasukan.Text = "IN" + DateTime.Now.ToString("yyMMddHHmmss");
            id_pemasukan.ReadOnly = true;

            // Tanggal
            tgl_pemasukan.Text = DateTime.Now.ToString("yyyy-MM-dd");

            // Placeholder TextBox / RichTextBox
            PlaceholderHelper.Set(nominal, "Masukkan nominal pemasukan");
            PlaceholderHelper.Set(keterangan, "Masukkan keterangan");

            // ComboBox Kategori
            kategori.SelectedIndex = -1;
            kategori.Text = "Pilih kategori";

            // ComboBox Sumber Dana
            sumberdana.SelectedIndex = -1;
            sumberdana.Text = "Pilih sumber dana";

            // ComboBox Metode Pembayaran
            metodepembayaran.SelectedIndex = -1;
            metodepembayaran.Text = "Pilih metode pembayaran";

            kategori.Focus();
        }
    }
}
