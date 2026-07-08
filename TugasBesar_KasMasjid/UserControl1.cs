using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing.Printing;



namespace TugasBesar_KasMasjid
{
    public partial class UserControl1 : UserControl
    {
        //LaporanHelper laporanHelper = new LaporanHelper();
        private readonly CultureInfo rupiah = new CultureInfo("id-ID");
        private readonly Koneksi Konn = new Koneksi();
        private KasRepository repo = new KasRepository();
        private PrintLaporan printer;
        Saldo saldo = new Saldo();


        public UserControl1()
        {
            InitializeComponent();
        }

        // Expose controls to parent form
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null)
                return;

            string jenis = e.Value.ToString();

            if (jenis == "Kas Masuk")
            {
                e.CellStyle.ForeColor = Color.Green;
                e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
            }
            else if (jenis == "Kas Keluar")
            {
                e.CellStyle.ForeColor = Color.Red;
                e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
            }
        }

        private Bitmap GetChartBitmap()
        {
            Bitmap bmp =
                new Bitmap(chart2.Width, chart2.Height);

            chart2.DrawToBitmap(
                bmp,
                new Rectangle(0, 0, chart2.Width, chart2.Height));

            return bmp;
        }

        private void RefreshSaldo()
        {
            saldo.HitungSaldo();

            lblSaldoSekarang.Text =
                "Total : " + saldo.SaldoSekarang.ToString("C0", rupiah);

            lblSaldoRekening.Text =
                "Rekening : " + saldo.SaldoRekening.ToString("C0", rupiah);

            lblSaldoTunai.Text =
                "Tunai : " + saldo.SaldoTunai.ToString("C0", rupiah);
        }

        private void printDocument1_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            if (printer != null)
                printer.PrintPage(sender, e);
        }

        private string GetNamaBulan(int bulan)
        {
            return new DateTime(2025, bulan, 1).ToString("MMM");
        }
        private void LoadGrafik()
        {
            chart2.Series.Clear();

            chart2.Series.Add("Kas Masuk");

            chart2.Series[0].ChartType =
                SeriesChartType.Column;

            DataTable dt = repo.GrafikBulanan();

            foreach (DataRow row in dt.Rows)
            {
                chart2.Series[0].Points.AddXY(
                    row["bulan"],
                    row["total"]);
            }
        }

        private void LoadData()
        {
            DataTable dt = repo.GetSemuaTransaksi();

            dataGridView1.DataSource = dt;
            //dataGridView1.DataSource = repo.GetSemuaTransaksi();
        }


        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            saldo.HitungSaldo();

            lblSaldoSekarang.Text =
                "Total : " +
                saldo.SaldoSekarang.ToString("C0", new CultureInfo("id-ID"));

            lblSaldoRekening.Text =
                "Rekening : " +
                saldo.SaldoRekening.ToString("C0", new CultureInfo("id-ID"));

            lblSaldoTunai.Text =
                "Tunai : " +
                saldo.SaldoTunai.ToString("C0", new CultureInfo("id-ID"));


            printDocument1.PrintPage += printDocument1_PrintPage;
            printPreviewDialog1.Document = printDocument1;

            LoadData();
            LoadGrafik();
        }

        public void RefreshLaporan()
        {
            LoadData();
            LoadGrafik();
            RefreshSaldo();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                dataGridView1.DataSource = repo.GetSemuaTransaksi();
            }
            else
            {
                dataGridView1.DataSource =
                    repo.CariTransaksi(txtSearch.Text.Trim());
            }
        }

        private void print_Click(object sender, EventArgs e)
        {
            Bitmap bmp = GetChartBitmap();
            chart2.DrawToBitmap(
                bmp,
                new Rectangle(0, 0, chart2.Width, chart2.Height));

            printer = new PrintLaporan(
                dataGridView1,
                bmp,
                lblSaldoSekarang.Text,
                lblSaldoRekening.Text,
                lblSaldoTunai.Text);

            printer.Reset();

            printPreviewDialog1.WindowState =
                FormWindowState.Maximized;

            printPreviewDialog1.ShowDialog();
        }

        private void btnDirectPrint_Click(object sender, EventArgs e)
        {
            Bitmap bmp = GetChartBitmap();
            chart2.DrawToBitmap(
                bmp,
                new Rectangle(0, 0, chart2.Width, chart2.Height));

            printer = new PrintLaporan(
                dataGridView1,
                bmp,
                lblSaldoSekarang.Text,
                lblSaldoRekening.Text,
                lblSaldoTunai.Text);

            printer.Reset();

            PrintDialog dlg = new PrintDialog();
            dlg.Document = printDocument1;

            if (dlg.ShowDialog() == DialogResult.OK)
                printDocument1.Print();
        }
    }
}