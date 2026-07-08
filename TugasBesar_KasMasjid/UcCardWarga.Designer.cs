namespace TugasBesar_KasMasjid
{
    partial class UcCardWarga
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblNama = new System.Windows.Forms.Label();
            this.lblNik = new System.Windows.Forms.Label();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTanggal = new System.Windows.Forms.Label();
            this.lblTempat = new System.Windows.Forms.Label();
            this.lblJk = new System.Windows.Forms.Label();
            this.lblNoHp = new System.Windows.Forms.Label();
            this.lblPekerjaan = new System.Windows.Forms.Label();
            this.lblAlamat = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::TugasBesar_KasMasjid.Properties.Resources.user_avatar;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(108, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(117, 114);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblNama
            // 
            this.lblNama.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNama.Font = new System.Drawing.Font("Emma Sophia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNama.Location = new System.Drawing.Point(0, 118);
            this.lblNama.Name = "lblNama";
            this.lblNama.Size = new System.Drawing.Size(339, 33);
            this.lblNama.TabIndex = 1;
            this.lblNama.Text = "nama";
            this.lblNama.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNik
            // 
            this.lblNik.BackColor = System.Drawing.Color.Transparent;
            this.lblNik.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNik.Location = new System.Drawing.Point(16, 144);
            this.lblNik.Name = "lblNik";
            this.lblNik.Size = new System.Drawing.Size(307, 27);
            this.lblNik.TabIndex = 4;
            this.lblNik.Text = "nik";
            this.lblNik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnHapus
            // 
            this.btnHapus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnHapus.Font = new System.Drawing.Font("Palatino Linotype", 12F);
            this.btnHapus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(222)))), ((int)(((byte)(196)))));
            this.btnHapus.Location = new System.Drawing.Point(231, 448);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(92, 36);
            this.btnHapus.TabIndex = 6;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = false;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(177)))), ((int)(((byte)(122)))));
            this.btnEdit.Font = new System.Drawing.Font("Palatino Linotype", 12F);
            this.btnEdit.Location = new System.Drawing.Point(98, 448);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(127, 36);
            this.btnEdit.TabIndex = 7;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.lblTempat);
            this.flowLayoutPanel1.Controls.Add(this.lblTanggal);
            this.flowLayoutPanel1.Controls.Add(this.lblPekerjaan);
            this.flowLayoutPanel1.Controls.Add(this.lblNoHp);
            this.flowLayoutPanel1.Controls.Add(this.lblJk);
            this.flowLayoutPanel1.Controls.Add(this.lblAlamat);
            this.flowLayoutPanel1.Controls.Add(this.lblStatus);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(11, 202);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(312, 240);
            this.flowLayoutPanel1.TabIndex = 8;
            this.flowLayoutPanel1.WrapContents = false;
            // 
            // lblTanggal
            // 
            this.lblTanggal.AutoSize = true;
            this.lblTanggal.Font = new System.Drawing.Font("Palatino Linotype", 10F);
            this.lblTanggal.Location = new System.Drawing.Point(3, 23);
            this.lblTanggal.Name = "lblTanggal";
            this.lblTanggal.Size = new System.Drawing.Size(103, 23);
            this.lblTanggal.TabIndex = 16;
            this.lblTanggal.Text = "tanggallahir";
            // 
            // lblTempat
            // 
            this.lblTempat.AutoSize = true;
            this.lblTempat.Font = new System.Drawing.Font("Palatino Linotype", 10F);
            this.lblTempat.Location = new System.Drawing.Point(3, 0);
            this.lblTempat.Name = "lblTempat";
            this.lblTempat.Size = new System.Drawing.Size(64, 23);
            this.lblTempat.TabIndex = 15;
            this.lblTempat.Text = "tempat";
            // 
            // lblJk
            // 
            this.lblJk.AutoSize = true;
            this.lblJk.Font = new System.Drawing.Font("Palatino Linotype", 10F);
            this.lblJk.Location = new System.Drawing.Point(3, 92);
            this.lblJk.Name = "lblJk";
            this.lblJk.Size = new System.Drawing.Size(24, 23);
            this.lblJk.TabIndex = 14;
            this.lblJk.Text = "jk";
            // 
            // lblNoHp
            // 
            this.lblNoHp.AutoSize = true;
            this.lblNoHp.Font = new System.Drawing.Font("Palatino Linotype", 10F);
            this.lblNoHp.Location = new System.Drawing.Point(3, 69);
            this.lblNoHp.Name = "lblNoHp";
            this.lblNoHp.Size = new System.Drawing.Size(49, 23);
            this.lblNoHp.TabIndex = 13;
            this.lblNoHp.Text = "nohp";
            // 
            // lblPekerjaan
            // 
            this.lblPekerjaan.AutoSize = true;
            this.lblPekerjaan.Font = new System.Drawing.Font("Palatino Linotype", 10F);
            this.lblPekerjaan.Location = new System.Drawing.Point(3, 46);
            this.lblPekerjaan.Name = "lblPekerjaan";
            this.lblPekerjaan.Size = new System.Drawing.Size(85, 23);
            this.lblPekerjaan.TabIndex = 12;
            this.lblPekerjaan.Text = "pekerjaan";
            // 
            // lblAlamat
            // 
            this.lblAlamat.AutoSize = true;
            this.lblAlamat.Font = new System.Drawing.Font("Palatino Linotype", 10F);
            this.lblAlamat.Location = new System.Drawing.Point(3, 115);
            this.lblAlamat.Name = "lblAlamat";
            this.lblAlamat.Size = new System.Drawing.Size(63, 23);
            this.lblAlamat.TabIndex = 11;
            this.lblAlamat.Text = "alamat";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Palatino Linotype", 10F);
            this.lblStatus.Location = new System.Drawing.Point(3, 138);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(57, 23);
            this.lblStatus.TabIndex = 17;
            this.lblStatus.Text = "status";
            // 
            // UcCardWarga
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(232)))), ((int)(((byte)(206)))));
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.lblNama);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.lblNik);
            this.Controls.Add(this.pictureBox1);
            this.Name = "UcCardWarga";
            this.Size = new System.Drawing.Size(342, 496);
            this.Load += new System.EventHandler(this.UcCardWarga_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.Label lblNik;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label lblTanggal;
        private System.Windows.Forms.Label lblTempat;
        private System.Windows.Forms.Label lblJk;
        private System.Windows.Forms.Label lblNoHp;
        private System.Windows.Forms.Label lblPekerjaan;
        private System.Windows.Forms.Label lblAlamat;
        private System.Windows.Forms.Label lblStatus;
    }
}
