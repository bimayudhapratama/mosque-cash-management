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
    public partial class UcCardWarga : UserControl
    {
        public string IdUser { get; set; }

        public event EventHandler EditClick;
        public event EventHandler DeleteClick;
        public UcCardWarga()
        {
            InitializeComponent();
        }

        public void SetData(
            string nama,
            string nik,
            string jk,
            string tempatLahir,
            DateTime tanggalLahir,
            string pekerjaan,
            string hp,
            string alamat,
            string status,
            bool isAdmin)
        {
            lblNama.Text = nama;

            if (isAdmin)
            {
                lblNik.Text = nik;
                lblTempat.Text = "Tempat Lahir : " + tempatLahir;
                lblTanggal.Text = "Tanggal      : " + tanggalLahir.ToString("dd MMMM yyyy");
                lblPekerjaan.Text = "Pekerjaan   : " + pekerjaan;
                lblNoHp.Text = "No. HP        : " + hp;
                lblJk.Text = "Jenis Kelamin : " + jk;
                lblAlamat.Text = "Alamat       : " + alamat;
                lblStatus.Text = "Status        : " + status;

                btnEdit.Visible = true;
                btnHapus.Visible = true;
            }
            else
            {
                lblNik.Visible = false;
                lblTempat.Visible = false;
                lblTanggal.Visible = false;
                lblPekerjaan.Visible = false;
                lblNoHp.Visible = false;

                lblJk.Text = "Jenis Kelamin : " + jk;
                lblAlamat.Text = "Alamat        : " + alamat;
                lblStatus.Text = "Status        : " + status;

                btnEdit.Visible = false;
                btnHapus.Visible = false;
            }
        }

        private void UcCardWarga_Load(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            DeleteClick?.Invoke(this, EventArgs.Empty);
        }
    }
}
