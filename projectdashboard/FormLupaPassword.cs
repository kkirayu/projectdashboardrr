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
    public partial class FormLupaPassword : Form
    {
        public FormLupaPassword()
        {
            InitializeComponent();
            txtPasswordBaru.PasswordChar = '*';
            txtKonfirmasiPassword.PasswordChar = '*';
        }

        private void btnKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Cek field kosong
            if 
                (txtPasswordBaru.Text == "" ||
                txtKonfirmasiPassword.Text == "")
            {
                MessageBox.Show("Semua field wajib diisi",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 2. Cek password hanya angka
           /* if (!txtPasswordBaru.Text.All(char.IsDigit))
            {
                MessageBox.Show("Password harus berupa angka",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }*/

            // 3. Cek minimal 6 digit
            if (txtPasswordBaru.Text.Length < 6)
            {
                MessageBox.Show("Password minimal 6 digit angka",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 4. Cek password & konfirmasi sama
            if (txtPasswordBaru.Text != txtKonfirmasiPassword.Text)
            {
                MessageBox.Show("Password dan Konfirmasi tidak sama",
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // 5. Jika lolos semua validasi
            MessageBox.Show(
                "Password berhasil diubah.\nSilakan login kembali.",
                "Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // 6. Tutup form dan kembali ke login
            this.Close();
        }
    }
}
