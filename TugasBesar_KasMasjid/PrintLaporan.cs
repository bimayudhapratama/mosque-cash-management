using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace TugasBesar_KasMasjid
{
    internal partial class PrintLaporan
    {
        private readonly DataGridView dgv;
        private readonly Bitmap chartImage;

        private readonly string saldoSekarang;
        private readonly string saldoRekening;
        private readonly string saldoTunai;

        private int currentRow = 0;
        private int currentPage = 1;

        private readonly Font titleFont = new Font("Arial",16,FontStyle.Bold);
        private readonly Font headerFont = new Font("Arial",10,FontStyle.Bold);
        private readonly Font bodyFont = new Font("Arial",9);

        public PrintLaporan(
            DataGridView dgv,
            Bitmap chartImage,
            string saldoSekarang,
            string saldoRekening,
            string saldoTunai)
        {
            this.dgv = dgv;
            this.chartImage = chartImage;
            this.saldoSekarang = saldoSekarang;
            this.saldoRekening = saldoRekening;
            this.saldoTunai = saldoTunai;
        }

        public void Reset()
        {
            currentRow = 0;
            currentPage = 1;
        }

        public void PrintPage(object sender, PrintPageEventArgs e)
        {
            if (currentPage == 1)
            {
                PrintTablePage(e);
            }
            else
            {
                PrintChartPage(e);
            }
        }

        private void PrintTablePage(PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int x = e.MarginBounds.Left;
            int y = e.MarginBounds.Top;

            DrawHeader(g, ref y);

            int[] w = {40,90,80,70,100,90,90,120};
            string[] h = {
                "No","ID","Tanggal","Jenis","Kategori",
                "Metode","Nominal","Keterangan"
            };

            int cx=x;
            for(int i=0;i<h.Length;i++)
            {
                g.FillRectangle(Brushes.LightGray,cx,y,w[i],25);
                g.DrawRectangle(Pens.Black,cx,y,w[i],25);
                g.DrawString(h[i],headerFont,Brushes.Black,
                    new RectangleF(cx+2,y+4,w[i]-4,20));
                cx+=w[i];
            }

            y+=25;

            while(currentRow<dgv.Rows.Count)
            {
                DataGridViewRow row=dgv.Rows[currentRow];

                if(row.IsNewRow)
                {
                    currentRow++;
                    continue;
                }

                if(y+25>e.MarginBounds.Bottom)
                {
                    e.HasMorePages=true;
                    return;
                }

                string[] data=
                {
                    (currentRow+1).ToString(),
                    Get(row,"id_transaksi"),
                    FormatDate(Get(row,"tanggal")),
                    Get(row,"jenis"),
                    Get(row,"kategori"),
                    Get(row,"metodepembayaran"),
                    FormatMoney(Get(row,"nominal")),
                    Get(row,"keterangan")
                };

                cx=x;
                for(int i=0;i<data.Length;i++)
                {
                    g.DrawRectangle(Pens.Black,cx,y,w[i],25);
                    g.DrawString(data[i],bodyFont,Brushes.Black,
                        new RectangleF(cx+2,y+4,w[i]-4,20));
                    cx+=w[i];
                }

                y+=25;
                currentRow++;
            }

            currentPage=2;
            e.HasMorePages=true;
        }

        private void DrawHeader(Graphics g, ref int y)
        {
            g.DrawString("LAPORAN KAS MASJID",titleFont,Brushes.Black,220,y);
            y+=35;
            g.DrawString("Tanggal Cetak : "+DateTime.Now.ToString("dd/MM/yyyy HH:mm"),bodyFont,Brushes.Black,50,y);
            y+=20;
            g.DrawString("Saldo Sekarang : "+saldoSekarang,bodyFont,Brushes.Black,50,y);
            y+=20;
            g.DrawString("Saldo Rekening : "+saldoRekening,bodyFont,Brushes.Black,50,y);
            y+=20;
            g.DrawString("Saldo Tunai : "+saldoTunai,bodyFont,Brushes.Black,50,y);
            y+=30;
        }

        private string Get(DataGridViewRow row,string col)
        {
            return row.Cells[col]?.Value?.ToString() ?? "";
        }

        private string FormatDate(string s)
        {
            if(DateTime.TryParse(s,out DateTime d))
                return d.ToString("dd/MM/yyyy");
            return s;
        }

        private string FormatMoney(string s)
        {
            if(decimal.TryParse(s,out decimal n))
                return "Rp "+n.ToString("N0");
            return s;
        }
    }
}
