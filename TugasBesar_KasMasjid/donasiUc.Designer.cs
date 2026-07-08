namespace TugasBesar_KasMasjid
{
    partial class donasiUc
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.bankopsi = new System.Windows.Forms.ComboBox();
            this.sidebarnya = new System.Windows.Forms.TableLayoutPanel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.batal = new System.Windows.Forms.Button();
            this.Kirim = new System.Windows.Forms.Button();
            this.anonim = new System.Windows.Forms.CheckBox();
            this.nominal = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.sidebarnya.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(225)))));
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 500);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(471, 50);
            this.panel1.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("Mogilte", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(465, 46);
            this.label1.TabIndex = 3;
            this.label1.Text = "DonasiQu";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bankopsi
            // 
            this.bankopsi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(219)))), ((int)(((byte)(187)))));
            this.bankopsi.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bankopsi.FormattingEnabled = true;
            this.bankopsi.Items.AddRange(new object[] {
            "BJB",
            "BRI",
            "Panin",
            "Jago",
            "Bank Emok"});
            this.bankopsi.Location = new System.Drawing.Point(3, 3);
            this.bankopsi.Name = "bankopsi";
            this.bankopsi.Size = new System.Drawing.Size(420, 32);
            this.bankopsi.TabIndex = 4;
            this.bankopsi.SelectedIndexChanged += new System.EventHandler(this.bankopsi_SelectedIndexChanged);
            // 
            // sidebarnya
            // 
            this.sidebarnya.ColumnCount = 1;
            this.sidebarnya.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sidebarnya.Controls.Add(this.bankopsi, 0, 0);
            this.sidebarnya.Controls.Add(this.nominal, 0, 1);
            this.sidebarnya.Controls.Add(this.anonim, 0, 2);
            this.sidebarnya.Controls.Add(this.panel3, 0, 4);
            this.sidebarnya.Location = new System.Drawing.Point(27, 93);
            this.sidebarnya.Name = "sidebarnya";
            this.sidebarnya.RowCount = 6;
            this.sidebarnya.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.sidebarnya.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.sidebarnya.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.sidebarnya.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.sidebarnya.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.sidebarnya.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.sidebarnya.Size = new System.Drawing.Size(426, 280);
            this.sidebarnya.TabIndex = 5;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.batal);
            this.panel3.Controls.Add(this.Kirim);
            this.panel3.Location = new System.Drawing.Point(3, 187);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(420, 40);
            this.panel3.TabIndex = 0;
            // 
            // batal
            // 
            this.batal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.batal.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.batal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(255)))), ((int)(((byte)(211)))));
            this.batal.Location = new System.Drawing.Point(224, 3);
            this.batal.Name = "batal";
            this.batal.Size = new System.Drawing.Size(90, 38);
            this.batal.TabIndex = 1;
            this.batal.Text = "Batal";
            this.batal.UseVisualStyleBackColor = false;
            this.batal.Click += new System.EventHandler(this.batal_Click);
            // 
            // Kirim
            // 
            this.Kirim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(158)))), ((int)(((byte)(81)))));
            this.Kirim.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Kirim.Location = new System.Drawing.Point(320, 3);
            this.Kirim.Name = "Kirim";
            this.Kirim.Size = new System.Drawing.Size(97, 35);
            this.Kirim.TabIndex = 0;
            this.Kirim.Text = "Kirim";
            this.Kirim.UseVisualStyleBackColor = false;
            this.Kirim.Click += new System.EventHandler(this.Kirim_Click);
            // 
            // anonim
            // 
            this.anonim.AutoSize = true;
            this.anonim.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.anonim.Location = new System.Drawing.Point(3, 95);
            this.anonim.Name = "anonim";
            this.anonim.Size = new System.Drawing.Size(221, 28);
            this.anonim.TabIndex = 7;
            this.anonim.Text = "Sembunyikan Nama";
            this.anonim.UseVisualStyleBackColor = true;
            // 
            // nominal
            // 
            this.nominal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(219)))), ((int)(((byte)(187)))));
            this.nominal.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nominal.Location = new System.Drawing.Point(3, 49);
            this.nominal.Name = "nominal";
            this.nominal.Size = new System.Drawing.Size(420, 34);
            this.nominal.TabIndex = 6;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(225)))));
            this.panel2.BackgroundImage = global::TugasBesar_KasMasjid.Properties.Resources.qr_code;
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel2.Location = new System.Drawing.Point(181, 447);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(90, 83);
            this.panel2.TabIndex = 1;
            this.panel2.Click += new System.EventHandler(this.scan_Click);
            // 
            // donasiUc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(183)))), ((int)(((byte)(132)))));
            this.Controls.Add(this.sidebarnya);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "donasiUc";
            this.Size = new System.Drawing.Size(471, 550);
            this.Load += new System.EventHandler(this.donasiq_load);
            this.sidebarnya.ResumeLayout(false);
            this.sidebarnya.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox bankopsi;
        private System.Windows.Forms.TableLayoutPanel sidebarnya;
        private System.Windows.Forms.TextBox nominal;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button batal;
        private System.Windows.Forms.Button Kirim;
        private System.Windows.Forms.CheckBox anonim;
    }
}
