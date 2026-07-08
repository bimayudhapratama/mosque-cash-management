using System;
using System.Windows.Forms;

namespace TugasBesar_KasMasjid
{
    public partial class dashboard : UserControl
    {
        private readonly string _username;

        public dashboard(string username)
        {
            InitializeComponent();

            _username = username;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        public void LoadDashboard(string username, string lokasi)
        {

            JadwalShalat jadwal = new JadwalShalat();

            jadwal.LoadJadwal(
                lokasi,
                _username,
                lblsubuh,
                lbldzuhur,
                lblasar,
                lblmagrib,
                lblisya,
                LblUcapan);
        }

        private void LblUcapan_Click(object sender, EventArgs e)
        {

        }
    }
}