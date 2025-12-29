using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace projectdashboard
{
    public partial class Form_Edit_Profilee : Form
    {
        public Form_Edit_Profilee()
        {
            InitializeComponent();
        }
        private void FormEditProfile_Load(object sender, EventArgs e)
        {
           
        
            txtNama.Text = frmLogin.LoginNama;
           
            txtnoHp.Text = frmLogin.LoginNoTelp;

            // password sengaja dikosongkan
            txtPassword.Text = "";
            txtRepeat.Text = "";
        }

        


        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            Form_Edit_Profilee f = new Form_Edit_Profilee();
            f.Show();
            this.Hide();
        }

        private void btnMateri_Click(object sender, EventArgs e)
        {
            FormMateri f = new FormMateri();
            f.Show();
            this.Hide();
        }

        private void btnKHS_Click(object sender, EventArgs e)
        {
            FormKHS f = new FormKHS();
            f.Show();
            this.Hide();
        }

        private void btnJadwal_Click(object sender, EventArgs e)
        {
            FormJadwal f = new FormJadwal();
            f.Show();
            this.Hide();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            FormDashboardMahasiswa f = new FormDashboardMahasiswa();
            f.Show();
            this.Hide();
        }

        private void btnGantiFoto_Click(object sender, EventArgs e)
        {
            
        
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image Files|*.jpg;*.png;*.jpeg";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                pictureProfile.Image = Image.FromFile(dlg.FileName);
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
           

            if (txtPassword.Text != txtRepeat.Text)
            {
                MessageBox.Show("Password tidak sama!");
                return;
            }

            string filePath = Path.Combine(Application.StartupPath, "users.txt");
            List<string> lines = File.ReadAllLines(filePath).ToList();

            // update data login di memory
            frmLogin.LoginNama = txtNama.Text;
         
            frmLogin.LoginNoTelp = txtnoHp.Text;

            if (txtPassword.Text != "")
                frmLogin.LoginPassword = txtPassword.Text;

            // CARI USER YANG LOGIN
            for (int i = 0; i < lines.Count; i++)
            {
                string[] data = lines[i].Split(',');

                if (data.Length >= 4 &&
                    data[2] == frmLogin.LoginNIM &&
                    data[3] == frmLogin.LoginPassword)
                {
                    lines[i] =
                        frmLogin.LoginNama + "," +
                        frmLogin.LoginEmail + "," +
                        frmLogin.LoginNIM + "," +
                        frmLogin.LoginPassword + "," +
                        frmLogin.LoginNoTelp;

                    break;
                }
            }

            File.WriteAllLines(filePath, lines);
            MessageBox.Show("Profil berhasil diperbarui!");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }
        public void UpdateSidebarPhoto(Image img)
        {
            pictureProfile.Image = img;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Apakah Anda yakin ingin logout?",
        "Konfirmasi Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                // Tampilkan Form Login
                frmLogin login = new frmLogin();
                login.Show();

                // Tutup semua form selain FrmLogin
                foreach (Form form in Application.OpenForms.Cast<Form>().ToList())
                {
                    if (!(form is frmLogin))
                    {
                        form.Close();
                    }
                }
            }
        }
    }
}

