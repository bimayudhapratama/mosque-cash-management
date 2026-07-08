using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TugasBesar_KasMasjid
{
        
    public partial class Form1 : Form
    {
        private SqlCommand cmd;
        private SqlCommand id_user_db;
        private DataSet ds;
        private SqlDataAdapter da;

        Koneksi Konn = new Koneksi();

        private bool this_login = true;
        private string id_user_text = "";

        public Form1()
        {
            InitializeComponent();
            PlaceholderHelper.Set(txtUsername, "Password");
            PlaceholderHelper.Set(id_user, "Id_User");
        }

        // biarkan kosong atau jangan dihilangkan
        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void kosongkan(object sender, EventArgs e)
        {
            txtPassword.Text = "";
            txtUsername.Text = "";
        }
        private void SignUp_Click(object sender, EventArgs e)
        {
            this_login = !this_login;

            if (this_login)
            {
                id_user.ReadOnly = false;
                id_user.Text = "";
                kosongkan(sender, e);
                judul.Text = "Login";
                txtPassword.Visible = false;
                txtUsername.PasswordChar = '*';
                PlaceholderHelper.Set(txtUsername, "Password");
                txtUsername.KeyPress -= ValidationHelper.OnlyLetters;
            }
            else
            {
                DateTime sekarang = DateTime.Now;
                Random random = new Random();
                id_user_text = random.Next(100,999) + sekarang.ToString("yyMMddHHss");

                id_user.ReadOnly = true;
                kosongkan(sender, e);
                judul.Text = "Sign Up";
                txtPassword.Visible = true;
                txtUsername.PasswordChar = '\0';
                PlaceholderHelper.Set(txtUsername, "Username");
                PlaceholderHelper.Set(txtPassword, "Password");
                txtUsername.KeyPress += ValidationHelper.OnlyLetters;
                id_user.Text = id_user_text;
            }

        }

        // login button
        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = Konn.GetConn();
            if (this_login)
            {
                try
                {
                    if (id_user.Text == "" || txtUsername.Text == "")
                    {
                        MessageBox.Show("Masukkan Data Dengan Benar!!");
                        return;
                    }

                    cmd = new SqlCommand(
                        "SELECT * FROM tb_user WHERE id_user = @id_user AND password = @password",
                        conn);

                    cmd.Parameters.AddWithValue("@id_user", id_user.Text);
                    cmd.Parameters.AddWithValue("@password", txtUsername.Text);

                    conn.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        MessageBox.Show("Login Berhasil!");
                        // Form Admin
                        string idUser = dr["id_user"].ToString();
                        string username = dr["username"].ToString();
                        bool isAdmin = Convert.ToBoolean(dr["is_admin"]);

                        main formMain = new main(idUser, username, isAdmin);
                        formMain.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("ID User atau Password Salah!");
                    }

                    dr.Close();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                try
                {
                    if (id_user.Text == "" || txtPassword.Text == "" || txtUsername.Text == "")
                    {
                        MessageBox.Show("Masukkan Data Dengan Benar!!");
                        return;
                    }
                    cmd = new SqlCommand("INSERT INTO tb_user(id_user,username, password) VALUES('" + id_user.Text + "','" + txtUsername.Text + "','" + txtPassword.Text + "')", conn);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Sign Up Berhasil");
 
                    this.Hide();
                    Form1 form1 = new Form1();
                    form1.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtPassword.Visible = false;
            txtUsername.PasswordChar = '*';
            
        }


    }
}
