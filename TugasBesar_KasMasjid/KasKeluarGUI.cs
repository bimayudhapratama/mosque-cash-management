using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace TugasBesar_KasMasjid
{
    public partial class KasKeluarGUI : UserControl
    {
        private KasKeluar kasKeluar = new KasKeluar();
        Saldo saldo = new Saldo();
        decimal saldoTersedia;
        public KasKeluarGUI()
        {
            InitializeComponent();
            ResetForm();
        }


        private void kasKeluar_Load(object sender, EventArgs e)
        {
            saldo.HitungSaldo();
            MessageBox.Show(
    "Saldo tersedia : " + saldoTersedia +
    "\nNominal : " + nominal.Text);
            // TextBox
            PlaceholderHelper.Set(nominal, "Masukkan nominal pengeluaran");
            PlaceholderHelper.Set(keterangan, "Masukkan keterangan pengeluaran");
            PlaceholderHelper.Set(penerima, "Masukkan nama penerima");

            // ComboBox
            kategori.SelectedIndex = -1;
            kategori.Text = "Pilih kategori";

            metodepembayaran.SelectedIndex = -1;
            metodepembayaran.Text = "Pilih metode pembayaran";

            // DateTimePicker
            tgl_pengeluaran.Text = DateTime.Now.ToString("yyyy-MM-dd");

            // ID Otomatis
            id_pengeluaran.Text = "OUT" + DateTime.Now.ToString("yyMMddHHmmss");
        }

        private void ResetForm()
        {
            id_pengeluaran.Text =
                "OUT" + DateTime.Now.ToString("yyMMddHHmmss");

            tgl_pengeluaran.Text = DateTime.Now.ToString("yyyy-MM-dd");
            penerima.Clear();
            kategori.SelectedIndex = -1;
            metodepembayaran.SelectedIndex = -1;
            nominal.Clear();
            keterangan.Text = "";
            kategori.Focus();
        }
        private void simpanpengeluaran_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(id_pengeluaran.Text) ||
                    string.IsNullOrWhiteSpace(tgl_pengeluaran.Text) ||
                    string.IsNullOrWhiteSpace(penerima.Text) ||
                    kategori.SelectedIndex == -1 ||
                    metodepembayaran.SelectedIndex == -1 ||
                    string.IsNullOrWhiteSpace(nominal.Text))
            {
                MessageBox.Show("Silakan lengkapi semua data!",
                                "Peringatan",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            string isiKeterangan = keterangan.Text;
            
            if (isiKeterangan == "Masukkan keterangan...")
                isiKeterangan = "";

            if (!decimal.TryParse(nominal.Text, out decimal nominalKeluar))
            {
                MessageBox.Show(
                    "Nominal tidak valid.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                nominal.Focus();
                return;
            }

            if (nominalKeluar <= 0)
            {
                MessageBox.Show(
                    "Nominal harus lebih dari 0.",
                    "Peringatan");

                nominal.Focus();
                return;
            }

            saldo.HitungSaldo();

            switch (metodepembayaran.Text)
            {
                case "Tunai":
                    saldoTersedia = saldo.SaldoTunai;
                    break;

                case "Transfer":
                case "QRIS":
                    saldoTersedia = saldo.SaldoRekening;
                    break;

                default:
                    saldoTersedia = 0;
                    break;
            }

            if (nominalKeluar > saldoTersedia)
            {
                MessageBox.Show(
                    "Saldo tidak mencukupi!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            bool berhasil = kasKeluar.Simpan(
                id_pengeluaran.Text.Trim(),
                DateTime.Parse(tgl_pengeluaran.Text),
                penerima.Text.Trim(),
                kategori.Text,
                metodepembayaran.Text,
                nominalKeluar,
                isiKeterangan
            );

            if (berhasil)
            {
                MessageBox.Show("Data pengeluaran berhasil disimpan.",
                                "Berhasil",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                // Bersihkan Form
                ResetForm();
            }
        }

        private void batalPengeluaran_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
