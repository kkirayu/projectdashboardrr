using projectdashboard;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;



namespace projectdashboard
{


    public partial class frmLogin : Form
    {
        public static string LoginNama;
        public static string LoginNIM;
        public static string LoginPassword;
        public static string LoginEmail;
        public static string LoginNoTelp;
        

        public frmLogin()
        {
            InitializeComponent();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

      



        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // 1️⃣ WAJIB DIISI
            if (username == "" || password == "")
            {
                MessageBox.Show("Username dan Password tidak boleh kosong!");
                return;
            }

            // 2️⃣ PASSWORD HARUS ANGKA
            /*if (!password.All(char.IsDigit))
            {
                MessageBox.Show("Password harus berupa angka!");
                return;
            }*/

            // 3️⃣ PASSWORD MINIMAL 6 DIGIT
            if (password.Length < 6)
            {
                MessageBox.Show("Password minimal 6 digit!");
                return;
            }

            // 4️⃣ CEK FILE
            string path = Application.StartupPath + "\\users.txt";
            if (!File.Exists(path))
            {
                MessageBox.Show("Belum ada data pengguna. Silakan register dulu.");
                return;
            }

            string[] lines = File.ReadAllLines(path);
            bool loginBerhasil = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string[] data = lines[i].Split(',');

                if (data.Length >= 4 &&
                    data[2] == username &&
                    data[3] == password)
                {
                    loginBerhasil = true;

                    // SIMPAN DATA LOGIN
                    LoginNama = data[0];
                    LoginEmail = data[1];
                    LoginNIM = data[2];
                    LoginPassword = data[3];
                    LoginNoTelp = data.Length > 4 ? data[4] : "";
                   

                    break;
                }
            }

            if (loginBerhasil)
            {
                MessageBox.Show("Login berhasil!");
                this.Hide();
                new FormDashboardMahasiswa().Show();
            }
            else
            {
                MessageBox.Show("Username atau password salah!");
            }
        }



      

        private void picturehome_Click(object sender, EventArgs e)
        {

        }

        private void linkLupaPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormLupaPassword lupa = new FormLupaPassword();
            lupa.ShowDialog();

        }
    }

}
    






