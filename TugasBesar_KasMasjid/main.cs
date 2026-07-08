using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TugasBesar_KasMasjid
{
    public partial class main : Form
    {
        private string _idUser;
        private string _username;
        private bool _isAdmin;

        private readonly KasMasukGUI pemasukan = new KasMasukGUI();
        private KasKeluarGUI pengeluaran;
        //private readonly KasKeluarGUI pengeluaran = new KasKeluarGUI();
        private readonly UserControl1 laporanUc = new UserControl1();
        private dashboard dashboardui;
        private donasiUc donasiUc;
        private inventaris inventarisuc = new inventaris();
        //KasKeluarGUI pengeluaran;


        public main(string idUser, string username, bool isAdmin)
        {
            InitializeComponent();

            _idUser = idUser;
            _username = username;
            _isAdmin = isAdmin;
        }
        private void BukaDashboard()
        {
            dashboardui = new dashboard(_username);
            dashboardui.LoadDashboard(_username, "Cirebon");

            TampilkanUserControl(dashboardui);
        }


        private void TampilkanUserControl(UserControl uc)
        {
            panelContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
            uc.BringToFront();
        }


        private void thisWarga()
        {
            btn_kaskeluar.Visible = false;
            btn_kasmasuk.Visible = false;
            donasibtn.Visible = true;

            sidebar.SetRow(laporan, 5);
            sidebar.SetRow(dataWarga, 7);
            sidebar.SetRow(donasibtn, 9);
            sidebar.SetRow(inventaris, 11);
            sidebar.SetRow(logout, 13);

        }
        private void main_Load(object sender, EventArgs e)
        {

            if (_isAdmin)
            {
                btn_kasmasuk.Visible = true;
                btn_kaskeluar.Visible = true;
                donasibtn.Visible = false;

                BukaDashboard();
                return;
            }

            thisWarga();

            CekDataWarga cek = new CekDataWarga();

            if (!cek.SudahIsiBiodata(_idUser))
            {
                biodata uc = new biodata(_idUser);

                uc.BiodataSelesai += (s, ev) =>
                {
                    BukaDashboard();
                };

                TampilkanUserControl(uc);

                return;
            }

            dashboardui = new dashboard(_username);
            dashboardui.LoadDashboard(_username, "Cirebon");

            TampilkanUserControl(dashboardui);
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }


        // tombol pindah halaman

        private void btn_kasmasuk_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void btn_kasmasuk_Click_1(object sender, EventArgs e)
        {
            TampilkanUserControl(pemasukan);
        }

        private void simpanpemasukan_Click(object sender, EventArgs e)
        {
            
        }

        private void batal_Click(object sender, EventArgs e)
        {
            
        }

        private void simpanpengeluaran_Click(object sender, EventArgs e)
        {

        }

        private void btn_kaskeluar_Click(object sender, EventArgs e)
        {
            if (pengeluaran == null || pengeluaran.IsDisposed)
                pengeluaran = new KasKeluarGUI();

            TampilkanUserControl(pengeluaran);
        }

        private void laporan_Click(object sender, EventArgs e)
        {
            laporanUc.RefreshLaporan();
            TampilkanUserControl(laporanUc);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataWarga_Click(object sender, EventArgs e)
        {
            DataWarga dw = new DataWarga(_isAdmin);

            dw.OpenPage += TampilkanUserControl;

            TampilkanUserControl(dw);
        }

        private void inventaris_Click(object sender, EventArgs e)
        {
            TampilkanUserControl(inventarisuc);
        }

        private void logout_Click(object sender, EventArgs e)
        {
            DialogResult hasil = MessageBox.Show(
                    "Apakah Anda yakin ingin logout?",
                    "Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (hasil == DialogResult.Yes)
            {
                Hide();

                using (Form1 login = new Form1())
                {
                    login.ShowDialog();
                }

                Close();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            BukaDashboard();
        }

        private void donasibtn_Click(object sender, EventArgs e)
        {
            TampilkanUserControl(new donasiUc(_idUser));
        }
    }
}
