using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projectdashboard
{

    public partial class FormJadwal : Form
    {
        


        bool isPengajuanActive = true;


        public FormJadwal()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            IsiInformasiDosen();

            panelPengajuan.Visible = true;
            panelinformasidosen.Visible = false;

            txtWA.Enabled = false;
            txtEmail.Enabled = false;
            txtGroup.Enabled = false;



        }



        private void picturehome_Click(object sender, EventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            FormDashboardMahasiswa f = new FormDashboardMahasiswa();
            f.Show();
            this.Hide();
        }

        private void btnJadwal_Click(object sender, EventArgs e)
        {
            FormJadwal f = new FormJadwal();
            f.Show();
            this.Hide();
        }

        private void btnKHS_Click(object sender, EventArgs e)
        {
            FormKHS f = new FormKHS();
            f.Show();
            this.Hide();
        }


        private void btnEditProfile_Click_1(object sender, EventArgs e)
        {
            Form_Edit_Profilee f = new Form_Edit_Profilee();
            f.Show();
            this.Hide();
        }

        private void btnMateri_Click_1(object sender, EventArgs e)
        {
            FormMateri f = new FormMateri();
            f.Show();
            this.Hide();
        }

        private void cmbkelastujuan_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void linkWA_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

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

        private void btnPengajuanpindah_Click(object sender, EventArgs e)
        {
            isPengajuanActive = true;

            panelPengajuan.Visible = true;
            panelinformasidosen.Visible = false;
        }

        private void btnInformasidosen_Click(object sender, EventArgs e)
        {
            isPengajuanActive = false;

            panelPengajuan.Visible = false;
            panelinformasidosen.Visible = true;

            lblDosen.Text = "Dr. Andi Saputra, S.Kom., M.Kom";
            lblruangn.Text = "Lab Komputer 2";
            lblJam.Text = "09.40 - 11.20";
            lblhri.Text = "Rabu";
        }
        private void IsiInformasiDosen()
        {
            lblDosen.Text = "Dr. Andi Saputra, S.Kom., M.Kom";
            lblruangn.Text = "Lab Komputer 2";
            lblJam.Text = "09.40 - 11.20";
            lblhri.Text = "Rabu";
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Ambil data dari form
            string mataKuliah = cmbmatkul.Text;
            string kelasTujuan = cmbKelas.Text;
            string alasan = richTextBox1.Text;

            // Validasi input
            if (mataKuliah == "" || kelasTujuan == "" || alasan == "")
            {
                MessageBox.Show(
                    "Mata kuliah, kelas tujuan, dan alasan wajib diisi!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Pesan sukses (simulasi pengajuan)
            MessageBox.Show(
                "Pengajuan pindah kelas berhasil!\n\n" +
                "Mata Kuliah : " + mataKuliah +
                "\nKelas Tujuan : " + kelasTujuan +
                "\nStatus : Menunggu Persetujuan",
                "Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Reset form
            cmbmatkul.SelectedIndex = -1;
            cmbKelas.SelectedIndex = -1;
            richTextBox1.Clear();
        }

        private void panelinformasidosen_Paint(object sender, PaintEventArgs e)
        {

        }

      

        private void button2_Click(object sender, EventArgs e)
        {
            txtWA.Enabled = true;
            txtEmail.Enabled = true;
            txtGroup.Enabled = true;

            MessageBox.Show("Mode edit link aktif");
        }
        private void FormJadwal_Load(object sender, EventArgs e)
        {
            panelPengajuan.Visible = true;
            panelinformasidosen.Visible = false;

            txtWA.Enabled = false;
            txtEmail.Enabled = false;
            txtGroup.Enabled = false;
        }
       
        private void linkWhatsaap_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "https://wa.me/" + txtWA.Text.Trim(),
                UseShellExecute = true
            });
        }

        private void linkEmaill_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "mailto:" + txtEmail.Text.Trim(),
                UseShellExecute = true
            });

        }

        private void linkGroupp_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = txtGroup.Text.Trim(),
                UseShellExecute = true
            });
        }
    }

}
      

