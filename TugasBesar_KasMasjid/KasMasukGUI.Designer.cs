namespace TugasBesar_KasMasjid
{
    partial class KasMasukGUI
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
            this.kasmasuk = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.id_pemasukan = new System.Windows.Forms.TextBox();
            this.tgl_pemasukan = new System.Windows.Forms.TextBox();
            this.kategori = new System.Windows.Forms.ComboBox();
            this.sumberdana = new System.Windows.Forms.ComboBox();
            this.nominal = new System.Windows.Forms.TextBox();
            this.metodepembayaran = new System.Windows.Forms.ComboBox();
            this.keterangan = new System.Windows.Forms.RichTextBox();
            this.simpanpemasukan = new System.Windows.Forms.Button();
            this.batal = new System.Windows.Forms.Button();
            this.kasmasuk.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // kasmasuk
            // 
            this.kasmasuk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(182)))));
            this.kasmasuk.Controls.Add(this.label1);
            this.kasmasuk.Controls.Add(this.flowLayoutPanel1);
            this.kasmasuk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kasmasuk.Location = new System.Drawing.Point(0, 0);
            this.kasmasuk.Name = "kasmasuk";
            this.kasmasuk.Size = new System.Drawing.Size(722, 508);
            this.kasmasuk.TabIndex = 18;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Dirty Old Town", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(136)))), ((int)(((byte)(115)))));
            this.label1.Location = new System.Drawing.Point(24, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(643, 38);
            this.label1.TabIndex = 13;
            this.label1.Text = "Input Pemasukan";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.id_pemasukan);
            this.flowLayoutPanel1.Controls.Add(this.tgl_pemasukan);
            this.flowLayoutPanel1.Controls.Add(this.kategori);
            this.flowLayoutPanel1.Controls.Add(this.sumberdana);
            this.flowLayoutPanel1.Controls.Add(this.nominal);
            this.flowLayoutPanel1.Controls.Add(this.metodepembayaran);
            this.flowLayoutPanel1.Controls.Add(this.keterangan);
            this.flowLayoutPanel1.Controls.Add(this.simpanpemasukan);
            this.flowLayoutPanel1.Controls.Add(this.batal);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(26, 95);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(5);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(643, 406);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // id_pemasukan
            // 
            this.id_pemasukan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.id_pemasukan.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.id_pemasukan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(125)))), ((int)(((byte)(93)))));
            this.id_pemasukan.Location = new System.Drawing.Point(13, 13);
            this.id_pemasukan.Name = "id_pemasukan";
            this.id_pemasukan.ReadOnly = true;
            this.id_pemasukan.Size = new System.Drawing.Size(614, 34);
            this.id_pemasukan.TabIndex = 0;
            // 
            // tgl_pemasukan
            // 
            this.tgl_pemasukan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.tgl_pemasukan.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tgl_pemasukan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(125)))), ((int)(((byte)(93)))));
            this.tgl_pemasukan.Location = new System.Drawing.Point(13, 53);
            this.tgl_pemasukan.Name = "tgl_pemasukan";
            this.tgl_pemasukan.Size = new System.Drawing.Size(614, 34);
            this.tgl_pemasukan.TabIndex = 1;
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
            "Infaq",
            "Sedekah",
            "Wakaf",
            "Donasi",
            "Hibah"});
            this.kategori.Location = new System.Drawing.Point(13, 93);
            this.kategori.Name = "kategori";
            this.kategori.Size = new System.Drawing.Size(614, 35);
            this.kategori.TabIndex = 2;
            // 
            // sumberdana
            // 
            this.sumberdana.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.sumberdana.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sumberdana.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(125)))), ((int)(((byte)(93)))));
            this.sumberdana.FormattingEnabled = true;
            this.sumberdana.Items.AddRange(new object[] {
            "Kotak Amal Jumat",
            "Kotak Amal Harian",
            "QRIS",
            "Donatur Tetap",
            "Donatur Umum"});
            this.sumberdana.Location = new System.Drawing.Point(13, 134);
            this.sumberdana.Name = "sumberdana";
            this.sumberdana.Size = new System.Drawing.Size(614, 35);
            this.sumberdana.TabIndex = 3;
            // 
            // nominal
            // 
            this.nominal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.nominal.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nominal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(125)))), ((int)(((byte)(93)))));
            this.nominal.Location = new System.Drawing.Point(13, 175);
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
            this.metodepembayaran.Location = new System.Drawing.Point(13, 215);
            this.metodepembayaran.Name = "metodepembayaran";
            this.metodepembayaran.Size = new System.Drawing.Size(614, 35);
            this.metodepembayaran.TabIndex = 5;
            // 
            // keterangan
            // 
            this.keterangan.Location = new System.Drawing.Point(13, 256);
            this.keterangan.Name = "keterangan";
            this.keterangan.Size = new System.Drawing.Size(614, 96);
            this.keterangan.TabIndex = 6;
            this.keterangan.Text = "";
            // 
            // simpanpemasukan
            // 
            this.simpanpemasukan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(95)))), ((int)(((byte)(46)))));
            this.simpanpemasukan.ForeColor = System.Drawing.Color.Beige;
            this.simpanpemasukan.Location = new System.Drawing.Point(13, 358);
            this.simpanpemasukan.Name = "simpanpemasukan";
            this.simpanpemasukan.Size = new System.Drawing.Size(117, 31);
            this.simpanpemasukan.TabIndex = 7;
            this.simpanpemasukan.Text = "Simpan";
            this.simpanpemasukan.UseVisualStyleBackColor = false;
            this.simpanpemasukan.Click += new System.EventHandler(this.simpanpemasukan_Click);
            // 
            // batal
            // 
            this.batal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.batal.ForeColor = System.Drawing.Color.Beige;
            this.batal.Location = new System.Drawing.Point(136, 358);
            this.batal.Name = "batal";
            this.batal.Size = new System.Drawing.Size(117, 31);
            this.batal.TabIndex = 8;
            this.batal.Text = "Batal";
            this.batal.UseVisualStyleBackColor = false;
            this.batal.Click += new System.EventHandler(this.batal_Click);
            // 
            // KasMasukGUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.kasmasuk);
            this.Name = "KasMasukGUI";
            this.Size = new System.Drawing.Size(722, 508);
            this.Load += new System.EventHandler(this.KasMasukGUI_Load);
            this.kasmasuk.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel kasmasuk;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.TextBox id_pemasukan;
        private System.Windows.Forms.TextBox tgl_pemasukan;
        private System.Windows.Forms.ComboBox kategori;
        private System.Windows.Forms.ComboBox sumberdana;
        private System.Windows.Forms.TextBox nominal;
        private System.Windows.Forms.ComboBox metodepembayaran;
        private System.Windows.Forms.RichTextBox keterangan;
        private System.Windows.Forms.Button simpanpemasukan;
        private System.Windows.Forms.Button batal;
    }
}
