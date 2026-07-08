using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TugasBesar_KasMasjid
{
    public partial class biodata : UserControl
    {
        private string _idUser;
        private bool _editMode;
        public event EventHandler BiodataSelesai;
        Koneksi Konn = new Koneksi();
        private bool tanggalDipilih;

        public biodata(string idUser, bool editMode = false)
        {
            InitializeComponent();

            _idUser = idUser;
            _editMode = editMode;
        }


        private void LoadBiodata()
        {
            try
            {
                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    string query = @"SELECT * FROM data_warga WHERE id_user = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", _idUser);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        namaLengkap.Text = dr["nama_lengkap"].ToString();
                        nik.Text = dr["nik"].ToString();
                        tempatlahir.Text = dr["tempat_lahir"].ToString();

                        tanggallahir.Value = Convert.ToDateTime(dr["tanggal_lahir"]);
                        tanggallahir.Format = DateTimePickerFormat.Long;

                        alamat.Text = dr["alamat"].ToString();
                        rt.Text = dr["rt"].ToString();
                        rw.Text = dr["rw"].ToString();
                        nohp.Text = dr["no_hp"].ToString();
                        pekerjaan.Text = dr["pekerjaan"].ToString();

                        jk.SelectedItem = dr["jenis_kelamin"].ToString();
                        status.SelectedItem = dr["status_pernikahan"].ToString();
                    }


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat memuat data:\n" + ex.Message);
            }
        }

        private void InisialisasiForm()
        {
            tanggalDipilih = false;

            id_user.Text = _idUser;
            id_user.ReadOnly = true;
            // Placeholder TextBox
            PlaceholderHelper.Set(namaLengkap, "Masukkan Nama Lengkap");
            PlaceholderHelper.Set(nik, "Masukkan NIK");
            PlaceholderHelper.Set(tempatlahir, "Masukkan Tempat Lahir");
            PlaceholderHelper.Set(alamat, "Masukkan Alamat");
            PlaceholderHelper.Set(rt, "RT");
            PlaceholderHelper.Set(rw, "RW");
            PlaceholderHelper.Set(nohp, "Masukkan Nomor HP");
            PlaceholderHelper.Set(pekerjaan, "Masukkan Pekerjaan");

            // ComboBox
            jk.SelectedIndex = -1;
            jk.Text = "Pilih Jenis Kelamin";

            status.SelectedIndex = -1;
            status.Text = "Pilih Status Pernikahan";

            
            tanggallahir.Format = DateTimePickerFormat.Custom;
            tanggallahir.CustomFormat = " ";

            if (_editMode)
            {
                label1.Text = "Edit Biodata";
                LoadBiodata();
            }
            else
            {
                label1.Text = "Isi Biodata";
            }
        }

        private void biodata_Load(object sender, EventArgs e)
        {
            BeginInvoke(new Action(() =>
            {
                InisialisasiForm();
            }));
        }

        private void tanggallahir_ValueChanged(object sender, EventArgs e)
        {
            tanggallahir.Format = DateTimePickerFormat.Long;
        }

        private void tanggallahir_CloseUp(object sender, EventArgs e)
        {
            if (tanggallahir.Value == DateTimePicker.MinimumDateTime)
            {
                tanggallahir.Format = DateTimePickerFormat.Custom;
                tanggallahir.CustomFormat = " ";
            }
        }

        private void tanggallahir_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
            {
                tanggallahir.Format = DateTimePickerFormat.Custom;
                tanggallahir.CustomFormat = " ";
            }
        }

        private void UpdateData()
        {
            try
            {
                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    string query = @"
UPDATE data_warga
SET
    nama_lengkap = @nama,
    nik = @nik,
    tempat_lahir = @tempat_lahir,
    tanggal_lahir = @tanggal_lahir,
    alamat = @alamat,
    rt = @rt,
    rw = @rw,
    no_hp = @no_hp,
    pekerjaan = @pekerjaan,
    jenis_kelamin = @jenis_kelamin,
    status_pernikahan = @status
WHERE id_user = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", _idUser);
                    cmd.Parameters.AddWithValue("@nama", namaLengkap.Text);
                    cmd.Parameters.AddWithValue("@nik", nik.Text);
                    cmd.Parameters.AddWithValue("@tempat_lahir", tempatlahir.Text);
                    cmd.Parameters.AddWithValue("@tanggal_lahir", tanggallahir.Value.Date);
                    cmd.Parameters.AddWithValue("@alamat", alamat.Text);
                    cmd.Parameters.AddWithValue("@rt", rt.Text);
                    cmd.Parameters.AddWithValue("@rw", rw.Text);
                    cmd.Parameters.AddWithValue("@no_hp", nohp.Text);
                    cmd.Parameters.AddWithValue("@pekerjaan", pekerjaan.Text);
                    cmd.Parameters.AddWithValue("@jenis_kelamin", jk.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@status", status.SelectedItem?.ToString());

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat memperbarui data:\n" + ex.Message);
            }
        }


        private void SimpanData()
        {
            try
            {
                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    string query = @"
INSERT INTO data_warga
(
    id_user,
    nama_lengkap,
    nik,
    jenis_kelamin,
    tempat_lahir,
    tanggal_lahir,
    alamat,
    rt,
    rw,
    no_hp,
    pekerjaan,
    status_pernikahan
)
VALUES
(
    @id,
    @nama,
    @nik,
    @jenis_kelamin,
    @tempat_lahir,
    @tanggal_lahir,
    @alamat,
    @rt,
    @rw,
    @no_hp,
    @pekerjaan,
    @status
)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", _idUser);
                    cmd.Parameters.AddWithValue("@nama", namaLengkap.Text);
                    cmd.Parameters.AddWithValue("@nik", nik.Text);
                    cmd.Parameters.AddWithValue("@jenis_kelamin", jk.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@tempat_lahir", tempatlahir.Text);
                    cmd.Parameters.AddWithValue("@tanggal_lahir", tanggallahir.Value.Date);
                    cmd.Parameters.AddWithValue("@alamat", alamat.Text);
                    cmd.Parameters.AddWithValue("@rt", rt.Text);
                    cmd.Parameters.AddWithValue("@rw", rw.Text);
                    cmd.Parameters.AddWithValue("@no_hp", nohp.Text);
                    cmd.Parameters.AddWithValue("@pekerjaan", pekerjaan.Text);
                    cmd.Parameters.AddWithValue("@status", status.SelectedItem?.ToString());

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menambahkan data:\n" + ex.Message);
            }
        }
           
        private bool ValidasiInput()
        {
            if (string.IsNullOrWhiteSpace(namaLengkap.Text) ||
                string.IsNullOrWhiteSpace(nik.Text) ||
                string.IsNullOrWhiteSpace(tempatlahir.Text) ||
                tanggallahir.Value == DateTimePicker.MinimumDateTime ||
                string.IsNullOrWhiteSpace(alamat.Text) ||
                string.IsNullOrWhiteSpace(rt.Text) ||
                string.IsNullOrWhiteSpace(rw.Text) ||
                string.IsNullOrWhiteSpace(nohp.Text) ||
                jk.SelectedIndex == -1 ||
                status.SelectedIndex == -1)
            {
                MessageBox.Show("Semua field harus diisi.");
                return false;
            }
            return true;
        }

        private void simpanpemasukan_Click(object sender, EventArgs e)
        {
            if (nohp.Text.Length < 10)
            {
                MessageBox.Show("Nomor HP harus minimal 10 digit.");
                nohp.Focus();
            }

            if (nik.Text.Length != 16)
            {
                MessageBox.Show("NIK harus 16 digit.");
                nik.Text = "";
                nik.Focus();
            }

            if (!ValidasiInput())
                return;

            if (_editMode)
                UpdateData();
            else
                SimpanData();

            MessageBox.Show("Biodata berhasil disimpan.");

            BiodataSelesai?.Invoke(this, EventArgs.Empty);
            _editMode = true;
        }

        private void tanggallahir_ValueChanged_1(object sender, EventArgs e)
        {
            tanggallahir.Format = DateTimePickerFormat.Custom;
            tanggallahir.CustomFormat = "dd MMMM yyyy"; 
        }

        private void nik_TextChanged(object sender, EventArgs e)
        {

        }

        private void nohp_TextChanged(object sender, EventArgs e)
        {

        }

        private void rt_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(rt.Text, out _))
            {
                MessageBox.Show("RT harus berupa angka.");
                rt.Focus();
            }

        }

        private void rw_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(rw.Text, out _))
            {
                MessageBox.Show("RW harus berupa angka.");
                rw.Focus();
            }
        }
    }
}