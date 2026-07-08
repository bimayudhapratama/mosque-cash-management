using System;
using System.Drawing;
using System.Drawing.Printing;

namespace TugasBesar_KasMasjid
{
    internal partial class PrintLaporan
    {
        private void PrintChartPage(PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int y = e.MarginBounds.Top;

            g.DrawString("LAPORAN GRAFIK KAS MASJID", titleFont, Brushes.Black, 170, y);
            y += 40;

            if (chartImage != null)
            {
                Rectangle area = new Rectangle(
                    e.MarginBounds.Left,
                    y,
                    e.MarginBounds.Width,
                    320);

                g.DrawImage(chartImage, area);
            }

            y += 340;

            g.DrawString("Ringkasan Saldo", headerFont, Brushes.Black, e.MarginBounds.Left, y);
            y += 25;
            g.DrawString("Saldo Sekarang : " + saldoSekarang, bodyFont, Brushes.Black, e.MarginBounds.Left, y);
            y += 20;
            g.DrawString("Saldo Rekening : " + saldoRekening, bodyFont, Brushes.Black, e.MarginBounds.Left, y);
            y += 20;
            g.DrawString("Saldo Tunai     : " + saldoTunai, bodyFont, Brushes.Black, e.MarginBounds.Left, y);

            DrawFooter(g, e);
            currentPage = 1;
            currentRow = 0;
            e.HasMorePages = false;
        }

        private void DrawFooter(Graphics g, PrintPageEventArgs e)
        {
            int y = e.MarginBounds.Bottom + 25;
            g.DrawLine(Pens.Gray, e.MarginBounds.Left, y - 5, e.MarginBounds.Right, y - 5);

            g.DrawString(
                "Dicetak : " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                bodyFont,
                Brushes.Gray,
                e.MarginBounds.Left,
                y);

            string page = "Halaman " + currentPage;
            SizeF s = g.MeasureString(page, bodyFont);

            g.DrawString(
                page,
                bodyFont,
                Brushes.Gray,
                e.MarginBounds.Right - s.Width,
                y);
        }

        // Ganti method PrintPage pada Bagian 1 menjadi:
        /*
        public void PrintPage(object sender, PrintPageEventArgs e)
        {
            if(currentPage==1)
            {
                PrintTablePage(e);
            }
            else
            {
                PrintChartPage(e);
            }
        }
        */
    }
}
