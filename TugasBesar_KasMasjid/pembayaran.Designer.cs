namespace TugasBesar_KasMasjid
{
    partial class pembayaran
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pembayaran));
            this.cancel = new System.Windows.Forms.Button();
            this.upprove = new System.Windows.Forms.Button();
            this.salin = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.NomorRekening = new System.Windows.Forms.Label();
            this.AtasNama = new System.Windows.Forms.Label();
            this.nominalTransfer = new System.Windows.Forms.Label();
            this.batas = new System.Windows.Forms.Label();
            this.bankTujuan = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblTimer = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cancel
            // 
            this.cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.cancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(255)))), ((int)(((byte)(211)))));
            this.cancel.Location = new System.Drawing.Point(241, 552);
            this.cancel.Name = "cancel";
            this.cancel.Size = new System.Drawing.Size(75, 23);
            this.cancel.TabIndex = 37;
            this.cancel.Text = "Cancel";
            this.cancel.UseVisualStyleBackColor = false;
            this.cancel.Click += new System.EventHandler(this.cancel_Click);
            // 
            // upprove
            // 
            this.upprove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(158)))), ((int)(((byte)(81)))));
            this.upprove.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.upprove.Location = new System.Drawing.Point(29, 551);
            this.upprove.Name = "upprove";
            this.upprove.Size = new System.Drawing.Size(171, 24);
            this.upprove.TabIndex = 36;
            this.upprove.Text = "saya sudah transfer";
            this.upprove.UseVisualStyleBackColor = false;
            this.upprove.Click += new System.EventHandler(this.upprove_Click);
            // 
            // salin
            // 
            this.salin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(191)))), ((int)(((byte)(164)))));
            this.salin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.salin.Location = new System.Drawing.Point(322, 552);
            this.salin.Name = "salin";
            this.salin.Size = new System.Drawing.Size(75, 23);
            this.salin.TabIndex = 35;
            this.salin.Text = "Salin";
            this.salin.UseVisualStyleBackColor = false;
            this.salin.Click += new System.EventHandler(this.salin_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(24, 531);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(392, 17);
            this.label7.TabIndex = 34;
            this.label7.Text = "------------------------------------------------";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(24, 332);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(392, 17);
            this.label6.TabIndex = 33;
            this.label6.Text = "------------------------------------------------";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(24, 349);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(374, 171);
            this.label5.TabIndex = 32;
            this.label5.Text = resources.GetString("label5.Text");
            // 
            // NomorRekening
            // 
            this.NomorRekening.AutoSize = true;
            this.NomorRekening.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NomorRekening.Location = new System.Drawing.Point(24, 194);
            this.NomorRekening.Name = "NomorRekening";
            this.NomorRekening.Size = new System.Drawing.Size(120, 17);
            this.NomorRekening.TabIndex = 31;
            this.NomorRekening.Text = "Nomor Rekening";
            // 
            // AtasNama
            // 
            this.AtasNama.AutoSize = true;
            this.AtasNama.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AtasNama.Location = new System.Drawing.Point(24, 220);
            this.AtasNama.Name = "AtasNama";
            this.AtasNama.Size = new System.Drawing.Size(80, 17);
            this.AtasNama.TabIndex = 30;
            this.AtasNama.Text = "Atas Nama";
            // 
            // nominalTransfer
            // 
            this.nominalTransfer.AutoSize = true;
            this.nominalTransfer.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nominalTransfer.Location = new System.Drawing.Point(24, 248);
            this.nominalTransfer.Name = "nominalTransfer";
            this.nominalTransfer.Size = new System.Drawing.Size(136, 17);
            this.nominalTransfer.TabIndex = 29;
            this.nominalTransfer.Text = "Nominal Transfer";
            // 
            // batas
            // 
            this.batas.AutoSize = true;
            this.batas.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.batas.Location = new System.Drawing.Point(24, 274);
            this.batas.Name = "batas";
            this.batas.Size = new System.Drawing.Size(168, 17);
            this.batas.TabIndex = 28;
            this.batas.Text = "Batas Waktu Transfer";
            // 
            // bankTujuan
            // 
            this.bankTujuan.AutoSize = true;
            this.bankTujuan.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bankTujuan.Location = new System.Drawing.Point(24, 166);
            this.bankTujuan.Name = "bankTujuan";
            this.bankTujuan.Size = new System.Drawing.Size(96, 17);
            this.bankTujuan.TabIndex = 27;
            this.bankTujuan.Text = "Bank Tujuan";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(24, 149);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(392, 17);
            this.label4.TabIndex = 26;
            this.label4.Text = "------------------------------------------------";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(24, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(344, 17);
            this.label3.TabIndex = 25;
            this.label3.Text = "Silakan transfer sesuai informasi berikut.";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(24, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(240, 17);
            this.label2.TabIndex = 24;
            this.label2.Text = "Terima kasih telah berdonasi.";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("Mogilte", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(19, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(400, 55);
            this.label1.TabIndex = 23;
            this.label1.Text = "DonasiQu";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId.Location = new System.Drawing.Point(26, 132);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(24, 17);
            this.lblId.TabIndex = 38;
            this.lblId.Text = "id";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblTimer
            // 
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new System.Drawing.Font("Cascadia Code", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.Location = new System.Drawing.Point(26, 301);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(168, 17);
            this.lblTimer.TabIndex = 39;
            this.lblTimer.Text = "Batas Waktu Transfer";
            // 
            // pembayaran
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(439, 585);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.cancel);
            this.Controls.Add(this.upprove);
            this.Controls.Add(this.salin);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.NomorRekening);
            this.Controls.Add(this.AtasNama);
            this.Controls.Add(this.nominalTransfer);
            this.Controls.Add(this.batas);
            this.Controls.Add(this.bankTujuan);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "pembayaran";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "pembayaran";
            this.Load += new System.EventHandler(this.pembayaran_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cancel;
        private System.Windows.Forms.Button upprove;
        private System.Windows.Forms.Button salin;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label NomorRekening;
        private System.Windows.Forms.Label AtasNama;
        private System.Windows.Forms.Label nominalTransfer;
        private System.Windows.Forms.Label batas;
        private System.Windows.Forms.Label bankTujuan;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblTimer;
    }
}