using System;
using System.Net;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace TugasBesar_KasMasjid
{
    internal class JadwalShalat
    {
        public void LoadJadwal(
            string lokasi,
            string username,
            Label lblSubuh,
            Label lblDzuhur,
            Label lblAsar,
            Label lblMagrib,
            Label lblIsya,
            Label lblUcapan)
        {
            try
            {
                lokasi = lokasi.Replace(" ", "%20");

                string url = $"https://api.aladhan.com/v1/timingsByCity?city={lokasi}&country=Indonesia&method=11";

                using (WebClient wc = new WebClient())
                {
                    string hasil = wc.DownloadString(url);

                    JObject json = JObject.Parse(hasil);

                    var waktu = json["data"]["timings"];

                    lblSubuh.Text = waktu["Fajr"].ToString();
                    lblDzuhur.Text = waktu["Dhuhr"].ToString();
                    lblAsar.Text = waktu["Asr"].ToString();
                    lblMagrib.Text = waktu["Maghrib"].ToString();
                    lblIsya.Text = waktu["Isha"].ToString();
                }

                int jam = DateTime.Now.Hour;

                if (jam >= 4 && jam < 11)
                {
                    lblUcapan.Text = $"Selamat pagi, {username}!";
                }
                else if (jam >= 11 && jam < 15)
                {
                    lblUcapan.Text = $"Selamat siang, {username}!";
                }
                else if (jam >= 15 && jam < 18)
                {
                    lblUcapan.Text = $"Selamat sore, {username}!";
                }
                else if (jam >= 18 && jam < 24)
                {
                    lblUcapan.Text = $"Selamat malam, {username}!";
                }
                else
                {
                    lblUcapan.Text = $"Selamat dini hari, {username}!";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengambil jadwal shalat.\n\n" + ex.Message);
            }
        }
    }
}