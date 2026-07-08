namespace TugasBesar_KasMasjid
{
    partial class KasKeluarGUI
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.kaskeluar = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.id_pengeluaran = new System.Windows.Forms.TextBox();
            this.tgl_pengeluaran = new System.Windows.Forms.TextBox();
            this.kategori = new System.Windows.Forms.ComboBox();
            this.penerima = new System.Windows.Forms.TextBox();
            this.nominal = new System.Windows.Forms.TextBox();
            this.metodepembayaran = new System.Windows.Forms.ComboBox();
            this.keterangan = new System.Windows.Forms.RichTextBox();
            this.simpanpengeluaran = new System.Windows.Forms.Button();
            this.batalPengeluaran = new System.Windows.Forms.Button();
            this.Pnl_Laporan = new System.Windows.Forms.Panel();
            this.print = new System.Windows.Forms.Button();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblSaldoTunai = new System.Windows.Forms.Label();
            this.lblSaldoRekening = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSaldoSekarang = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.kaskeluar.SuspendLayout();
            this.flowLayoutPanel2.SuspendLayout();
            this.Pnl_Laporan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // kaskeluar
            // 
            this.kaskeluar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(182)))));
            this.kaskeluar.Controls.Add(this.label8);
            this.kaskeluar.Controls.Add(this.flowLayoutPanel2);
            this.kaskeluar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kaskeluar.Location = new System.Drawing.Point(0, 0);
            this.kaskeluar.Name = "kaskeluar";
            this.kaskeluar.Size = new System.Drawing.Size(690, 493);
            this.kaskeluar.TabIndex = 20;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Dirty Old Town", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(136)))), ((int)(((byte)(115)))));
            this.label8.Location = new System.Drawing.Point(24, 39);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(643, 38);
            this.label8.TabIndex = 13;
            this.label8.Text = "Input Pengeluaran";
            this.label8.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Controls.Add(this.id_pengeluaran);
            this.flowLayoutPanel2.Controls.Add(this.tgl_pengeluaran);
            this.flowLayoutPanel2.Controls.Add(this.kategori);
            this.flowLayoutPanel2.Controls.Add(this.penerima);
            this.flowLayoutPanel2.Controls.Add(this.nominal);
            this.flowLayoutPanel2.Controls.Add(this.metodepembayaran);
            this.flowLayoutPanel2.Controls.Add(this.keterangan);
            this.flowLayoutPanel2.Controls.Add(this.simpanpengeluaran);
            this.flowLayoutPanel2.Controls.Add(this.batalPengeluaran);
            this.flowLayoutPanel2.Controls.Add(this.Pnl_Laporan);
            this.flowLayoutPanel2.Location = new System.Drawing.Point(24, 82);
            this.flowLayoutPanel2.Margin = new System.Windows.Forms.Padding(5);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPanel2.Size = new System.Drawing.Size(643, 406);
            this.flowLayoutPanel2.TabIndex = 0;
            // 
            // id_pengeluaran
            // 
            this.id_pengeluaran.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.id_pengeluaran.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.id_pengeluaran.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(125)))), ((int)(((byte)(93)))));
            this.id_pengeluaran.Location = new System.Drawing.Point(13, 13);
            this.id_pengeluaran.Name = "id_pengeluaran";
            this.id_pengeluaran.ReadOnly = true;
            this.id_pengeluaran.Size = new System.Drawing.Size(614, 34);
            this.id_pengeluaran.TabIndex = 0;
            // 
            // tgl_pengeluaran
            // 
            this.tgl_pengeluaran.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.tgl_pengeluaran.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tgl_pengeluaran.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(125)))), ((int)(((byte)(93)))));
            this.tgl_pengeluaran.Location = new System.Drawing.Point(13, 53);
            this.tgl_pengeluaran.Name = "tgl_pengeluaran";
            this.tgl_pengeluaran.Size = new System.Drawing.Size(614, 34);
            this.tgl_pengeluaran.TabIndex = 1;
            // 
            // kategori
            // 
            this.kategori.AutoCompleteCustomSource.AddRange(new string[] {
            "                \"Infaq\",",
            "                \"Sedekah\",",
            "                \"Wakaf\",",
            "                \"Donasi\",",
            "                \"Hibah\""});
            this.kategori.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.kategori.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kategori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(125)))), ((int)(((byte)(93)))));
            this.kategori.FormattingEnabled = true;
            this.kategori.Items.AddRange(new object[] {
            "Listrik",
            "Air",
            "Internet ",
            "Kebersihan",
            "Perawatan Bangunan",
            "Perawatan Inventaris",
            "Pembelian Inventaris",
            "ATK",
            "Perlengkapan Ibadah",
            "Honor Imam",
            "Honor Khatib",
            "Honor Muadzin",
            "Honor Marbot",
            "Kegiatan Keagamaan",
            "Santunan",
            "Konsumsi",
            "Transportasi",
            "Keamanan",
            "Administrasi",
            "Lain-lain"});
            this.kategori.Location = new System.Drawing.Point(13, 93);
            this.kategori.Name = "kategori";
            this.kategori.Size = new System.Drawing.Size(614, 35);
            this.kategori.TabIndex = 2;
            // 
            // penerima
            // 
            this.penerima.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.penerima.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.penerima.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(125)))), ((int)(((byte)(93)))));
            this.penerima.Location = new System.Drawing.Point(13, 134);
            this.penerima.Name = "penerima";
            this.penerima.Size = new System.Drawing.Size(614, 34);
            this.penerima.TabIndex = 9;
            // 
            // nominal
            // 
            this.nominal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.nominal.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nominal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(125)))), ((int)(((byte)(93)))));
            this.nominal.Location = new System.Drawing.Point(13, 174);
            this.nominal.Name = "nominal";
            this.nominal.Size = new System.Drawing.Size(614, 34);
            this.nominal.TabIndex = 4;
            // 
            // metodepembayaran
            // 
            this.metodepembayaran.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.metodepembayaran.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.metodepembayaran.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(125)))), ((int)(((byte)(93)))));
            this.metodepembayaran.FormattingEnabled = true;
            this.metodepembayaran.Items.AddRange(new object[] {
            "Tunai",
            "Transfer",
            "QRIS"});
            this.metodepembayaran.Location = new System.Drawing.Point(13, 214);
            this.metodepembayaran.Name = "metodepembayaran";
            this.metodepembayaran.Size = new System.Drawing.Size(614, 35);
            this.metodepembayaran.TabIndex = 5;
            // 
            // keterangan
            // 
            this.keterangan.Location = new System.Drawing.Point(13, 255);
            this.keterangan.Name = "keterangan";
            this.keterangan.Size = new System.Drawing.Size(614, 96);
            this.keterangan.TabIndex = 6;
            this.keterangan.Text = "";
            // 
            // simpanpengeluaran
            // 
            this.simpanpengeluaran.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(95)))), ((int)(((byte)(46)))));
            this.simpanpengeluaran.ForeColor = System.Drawing.Color.Beige;
            this.simpanpengeluaran.Location = new System.Drawing.Point(13, 357);
            this.simpanpengeluaran.Name = "simpanpengeluaran";
            this.simpanpengeluaran.Size = new System.Drawing.Size(117, 31);
            this.simpanpengeluaran.TabIndex = 7;
            this.simpanpengeluaran.Text = "Simpan";
            this.simpanpengeluaran.UseVisualStyleBackColor = false;
            this.simpanpengeluaran.Click += new System.EventHandler(this.simpanpengeluaran_Click);
            // 
            // batalPengeluaran
            // 
            this.batalPengeluaran.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.batalPengeluaran.ForeColor = System.Drawing.Color.Beige;
            this.batalPengeluaran.Location = new System.Drawing.Point(136, 357);
            this.batalPengeluaran.Name = "batalPengeluaran";
            this.batalPengeluaran.Size = new System.Drawing.Size(117, 31);
            this.batalPengeluaran.TabIndex = 8;
            this.batalPengeluaran.Text = "Batal";
            this.batalPengeluaran.UseVisualStyleBackColor = false;
            this.batalPengeluaran.Click += new System.EventHandler(this.batalPengeluaran_Click);
            // 
            // Pnl_Laporan
            // 
            this.Pnl_Laporan.Controls.Add(this.print);
            this.Pnl_Laporan.Controls.Add(this.chart1);
            this.Pnl_Laporan.Controls.Add(this.lblSaldoTunai);
            this.Pnl_Laporan.Controls.Add(this.lblSaldoRekening);
            this.Pnl_Laporan.Controls.Add(this.txtSearch);
            this.Pnl_Laporan.Controls.Add(this.lblSaldoSekarang);
            this.Pnl_Laporan.Controls.Add(this.dataGridView1);
            this.Pnl_Laporan.Location = new System.Drawing.Point(13, 394);
            this.Pnl_Laporan.Name = "Pnl_Laporan";
            this.Pnl_Laporan.Size = new System.Drawing.Size(712, 523);
            this.Pnl_Laporan.TabIndex = 14;
            // 
            // print
            // 
            this.print.BackColor = System.Drawing.Color.Beige;
            this.print.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.print.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(91)))), ((int)(((byte)(68)))));
            this.print.Location = new System.Drawing.Point(243, 243);
            this.print.Name = "print";
            this.print.Size = new System.Drawing.Size(70, 30);
            this.print.TabIndex = 14;
            this.print.Text = "Print";
            this.print.UseVisualStyleBackColor = false;
            // 
            // chart1
            // 
            chartArea4.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chart1.Legends.Add(legend4);
            this.chart1.Location = new System.Drawing.Point(319, 19);
            this.chart1.Name = "chart1";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chart1.Series.Add(series4);
            this.chart1.Size = new System.Drawing.Size(377, 254);
            this.chart1.TabIndex = 5;
            this.chart1.Text = "chart1";
            // 
            // lblSaldoTunai
            // 
            this.lblSaldoTunai.AutoSize = true;
            this.lblSaldoTunai.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoTunai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(83)))), ((int)(((byte)(14)))));
            this.lblSaldoTunai.Location = new System.Drawing.Point(23, 141);
            this.lblSaldoTunai.Name = "lblSaldoTunai";
            this.lblSaldoTunai.Size = new System.Drawing.Size(162, 25);
            this.lblSaldoTunai.TabIndex = 4;
            this.lblSaldoTunai.Text = "Saldo Sekarang";
            // 
            // lblSaldoRekening
            // 
            this.lblSaldoRekening.AutoSize = true;
            this.lblSaldoRekening.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoRekening.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(83)))), ((int)(((byte)(14)))));
            this.lblSaldoRekening.Location = new System.Drawing.Point(23, 96);
            this.lblSaldoRekening.Name = "lblSaldoRekening";
            this.lblSaldoRekening.Size = new System.Drawing.Size(173, 25);
            this.lblSaldoRekening.TabIndex = 3;
            this.lblSaldoRekening.Text = "Saldo direkening";
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(245)))), ((int)(((byte)(221)))));
            this.txtSearch.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(83)))), ((int)(((byte)(14)))));
            this.txtSearch.Location = new System.Drawing.Point(17, 243);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(220, 30);
            this.txtSearch.TabIndex = 2;
            // 
            // lblSaldoSekarang
            // 
            this.lblSaldoSekarang.AutoSize = true;
            this.lblSaldoSekarang.Font = new System.Drawing.Font("Franklin Gothic Medium", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoSekarang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(83)))), ((int)(((byte)(14)))));
            this.lblSaldoSekarang.Location = new System.Drawing.Point(33, 44);
            this.lblSaldoSekarang.Name = "lblSaldoSekarang";
            this.lblSaldoSekarang.Size = new System.Drawing.Size(181, 29);
            this.lblSaldoSekarang.TabIndex = 1;
            this.lblSaldoSekarang.Text = "Saldo Sekarang";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(17, 279);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(679, 227);
            this.dataGridView1.TabIndex = 0;
            // 
            // KasKeluarGUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.kaskeluar);
            this.Name = "KasKeluarGUI";
            this.Size = new System.Drawing.Size(690, 493);
            this.Load += new System.EventHandler(this.kasKeluar_Load);
            this.kaskeluar.ResumeLayout(false);
            this.flowLayoutPanel2.ResumeLayout(false);
            this.flowLayoutPanel2.PerformLayout();
            this.Pnl_Laporan.ResumeLayout(false);
            this.Pnl_Laporan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel kaskeluar;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.TextBox id_pengeluaran;
        private System.Windows.Forms.TextBox tgl_pengeluaran;
        private System.Windows.Forms.ComboBox kategori;
        private System.Windows.Forms.TextBox penerima;
        private System.Windows.Forms.TextBox nominal;
        private System.Windows.Forms.ComboBox metodepembayaran;
        private System.Windows.Forms.RichTextBox keterangan;
        private System.Windows.Forms.Button simpanpengeluaran;
        private System.Windows.Forms.Button batalPengeluaran;
        private System.Windows.Forms.Panel Pnl_Laporan;
        private System.Windows.Forms.Button print;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Label lblSaldoTunai;
        private System.Windows.Forms.Label lblSaldoRekening;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSaldoSekarang;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
