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
    public partial class pembayaran : Form
    {
        private readonly string _idPemasukan;
        private readonly decimal _nominal;
        //private readonly string _namaDonatur;
        private readonly string _bank;
        private readonly string _noRekening;
        private readonly string _atasNama;
        private readonly DateTime _expired;

        public bool PembayaranBerhasil { get; private set; }

        public pembayaran(
            string idPemasukan,
            decimal nominal,
            string bank,
            string noRekening,
            string atasNama)
        {
            InitializeComponent();

            _idPemasukan = idPemasukan;
            _nominal = nominal;
            _bank = bank;
            _noRekening = noRekening;
            _atasNama = atasNama;

            _expired = DateTime.Now.AddHours(24);
        }

        private void pembayaran_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("Load Dipanggil");
            lblId.Text = "ID Donasi: " + _idPemasukan;
            bankTujuan.Text = "Bank Tujuan: " + _bank;
            NomorRekening.Text = "Nomor Rekening: " + _noRekening;
            nominalTransfer.Text = "Nominal Donasi : Rp " + _nominal.ToString("N0");
            AtasNama.Text = "Atas Nama: " + _atasNama;
            batas.Text = "Batas Waktu Pembayaran: " +
                _expired.ToString("dd MMMM yyyy HH:mm");

            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            TimeSpan sisa = _expired - DateTime.Now;

            if (sisa.TotalSeconds <= 0)
            {
                timer1.Stop();

                batas.Text = "Waktu pembayaran habis.";

                upprove.Enabled = false;
            }
            else
            {
                lblTimer.Text =
                    sisa.ToString(@"hh\:mm\:ss");
            }
        }
        private void upprove_Click(object sender, EventArgs e)
        {
            DialogResult hasil = MessageBox.Show(
                "Apakah Anda yakin telah melakukan transfer sesuai nominal yang tertera?\n\nPada versi berikutnya proses ini akan diverifikasi secara otomatis melalui payment gateway.",
                "Konfirmasi Pembayaran",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (hasil == DialogResult.No)
                return;

            PembayaranBerhasil = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void salin_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(_noRekening);

            MessageBox.Show(
                "Nomor rekening berhasil disalin.",
                "Informasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
