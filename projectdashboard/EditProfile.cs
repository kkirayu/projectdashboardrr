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
    public partial class FormEditProfile : Form
    {
        public FormEditProfile()
        {
            InitializeComponent();
        }
        

        private void FormEditProfile_Load(object sender, EventArgs e)
        {

        }

        private void btnDashboard_Click_1(object sender, EventArgs e)
        {
            FormDashboardMahasiswa f = new FormDashboardMahasiswa();
            f.Show();
            this.Hide();
        }

        private void btnEditProfile_Click_1(object sender, EventArgs e)
        {
            FormEditProfile f = new FormEditProfile();
            f.Show();
            this.Hide();
        }

        private void btnMateri_Click_1(object sender, EventArgs e)
        {
            FormMateri f = new FormMateri();
            f.Show();
            this.Hide();
        }

        private void btnKHS_Click_1(object sender, EventArgs e)
        {
            FormKHS f = new FormKHS();
            f.Show();
            this.Hide();
        }

        private void btnJadwal_Click_1(object sender, EventArgs e)
        {
            FormJadwal f = new FormJadwal();
            f.Show();
            this.Hide();
        }
    }
}
