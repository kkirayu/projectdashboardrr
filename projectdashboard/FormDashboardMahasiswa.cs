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

    public partial class FormDashboardMahasiswa : Form
    {
        public static string NamaLogin = "Reva";
        public static string NIMLogin = "24.11.6240";


        public FormDashboardMahasiswa()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            Inisialisasiisijadwal();
            InisialisasiListViewUjian();
            InisialisasiListViewDaftarTugas();
            IsiDataTugas();
            InisialisasiListViewRekapPresensi();
            LoadRekapPresensi();
            IsiInformasiMahasiswa();
            IsiJadwalHariIni();
            IsiJadwalUjianRingkas();





        }
        public FormDashboardMahasiswa(string nama, string nim)
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;


         

            
        }
        private void FormDashboardMahasiswa_Load(object sender, EventArgs e)
        {
            IsiInformasiMahasiswa();
        }

        private void IsiInformasiMahasiswa()
        {
            lblNama.Text = NamaLogin;
            lblNIM.Text = NIMLogin;
            lblStatus.Text = "Aktif";
            lblSemester.Text = HitungSemester(NIMLogin).ToString();
        }



       



        private int HitungSemester(string nim)
        {
            if (string.IsNullOrEmpty(nim) || nim.Length < 2)
                return 1;

            int angkatan = int.Parse(nim.Substring(0, 2));
            int tahunSekarang = DateTime.Now.Year % 100;

            return (tahunSekarang - angkatan) * 2 + 1;
        }




        private void Inisialisasiisijadwal()
        {
            listViewJadwal.View = View.Details;
            listViewJadwal.FullRowSelect = true;
            listViewJadwal.GridLines = true;
            listViewJadwal.AutoResizeColumns(ColumnHeaderAutoResizeStyle.None);
            listViewJadwal.Scrollable = true;

            listViewJadwal.Columns.Clear(); // WAJIB, supaya tidak dobel kolom!


            listViewJadwal.Columns.Add("Mata Kuliah", 150, HorizontalAlignment.Left);
            listViewJadwal.Columns.Add("Hari & jam", 150, HorizontalAlignment.Left);
            listViewJadwal.Columns.Add("Ruang", 80, HorizontalAlignment.Center);
            listViewJadwal.Columns.Add("Dosen", 200, HorizontalAlignment.Center);
            listViewJadwal.Columns.Add("Status", 80, HorizontalAlignment.Center);
        }

        private void IsiJadwalHariIni()
        {
            listViewJadwal.Items.Clear();

            // Matematika Diskrit
            ListViewItem mtk = new ListViewItem("Matematika Diskrit");
            mtk.SubItems.Add("Senin, 08.00 - 09.40");
            mtk.SubItems.Add("5.2.1");
            mtk.SubItems.Add("Novi Prisma Yunita, M.Kom");
            mtk.SubItems.Add("Aktif");
            listViewJadwal.Items.Add(mtk);

            // Pemrograman Lanjut
            ListViewItem pl = new ListViewItem("Pemrograman Lanjut");
            pl.SubItems.Add("Senin, 15.30 - 17.10");
            pl.SubItems.Add("7.3.2");
            pl.SubItems.Add("Yudha Riwanto, M.Kom");
            pl.SubItems.Add("Aktif");
            listViewJadwal.Items.Add(pl);
        }

        private void InisialisasiListViewUjian()
        {
            listViewUjian.View = View.Details;
            listViewUjian.FullRowSelect = true;
            listViewUjian.GridLines = true;
            listViewUjian.Scrollable = true;
            listViewUjian.AutoResizeColumns(ColumnHeaderAutoResizeStyle.None);


            // Supaya kolom tidak ganda waktu dipanggil 2x
            listViewUjian.Columns.Clear();

            // Menambahkan kolom

            listViewUjian.Columns.Add("Mata Kuliah", 150, HorizontalAlignment.Left);
            listViewUjian.Columns.Add("Tanggal", 150, HorizontalAlignment.Center);
            listViewUjian.Columns.Add("Jam", 100, HorizontalAlignment.Center);
            listViewUjian.Columns.Add("Ruangan", 100, HorizontalAlignment.Center);
            listViewUjian.Columns.Add("Jenis UTS/UAS", 90, HorizontalAlignment.Center);
            listViewUjian.Columns.Add("Kehadiran Y/T", 90, HorizontalAlignment.Center);
        }
        private void IsiJadwalUjianRingkas()
        {
            listViewUjian.Items.Clear();

            // Contoh 1: Pemrograman Lanjut
            ListViewItem ujian1 = new ListViewItem("Pemrograman Lanjut");
            ujian1.SubItems.Add("10 Januari 2026");
            ujian1.SubItems.Add("15.30 - 17.10");
            ujian1.SubItems.Add("7.3.2");
            ujian1.SubItems.Add("UAS");
            ujian1.SubItems.Add("Y");

            // Contoh 2: Matematika Diskrit
            ListViewItem ujian2 = new ListViewItem("Matematika Diskrit");
            ujian2.SubItems.Add("8 Januari 2026");
            ujian2.SubItems.Add("08.00 - 09.40");
            ujian2.SubItems.Add("5.2.1");
            ujian2.SubItems.Add("UAS");
            ujian2.SubItems.Add("Y");

            listViewUjian.Items.Add(ujian1);
            listViewUjian.Items.Add(ujian2);
        }



        private void btnDashboard_Click(object sender, EventArgs e)
        {
            FormDashboardMahasiswa f = new FormDashboardMahasiswa();
            f.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void btnKhs_Click(object sender, EventArgs e)
        {
        }
       

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnJadwal_Click(object sender, EventArgs e)
        {
            FormJadwal f = new FormJadwal();
            f.Show();
            this.Hide();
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {


            {

            }

        }

        private void btnKHS_Click_1(object sender, EventArgs e)
        {
            FormKHS f = new FormKHS();
            f.Show();
            this.Hide();
        }

        private void btnMateri_Click(object sender, EventArgs e)
        {
            FormMateri f = new FormMateri();
            f.Show();
            this.Hide();
        }




        private void btnEditProfile_Click_1(object sender, EventArgs e)
        {
            Form_Edit_Profilee f = new Form_Edit_Profilee();
            f.Show();
            this.Hide();
        }
        public void UpdateSidebarPhoto(Image img)
        {
            pictureBox.Image = img;
        }

        private void listViewJadwal_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridViewJdwlUjian_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void InisialisasiListViewDaftarTugas()
        {
            {
                lvDaftarTugas.View = View.Details;
                lvDaftarTugas.FullRowSelect = true;
                lvDaftarTugas.GridLines = true;
                lvDaftarTugas.Scrollable = true;

                lvDaftarTugas.Columns.Clear();

                lvDaftarTugas.Columns.Add("Mata Kuliah", 150, HorizontalAlignment.Left);
                lvDaftarTugas.Columns.Add("Nama Tugas", 220, HorizontalAlignment.Left);
                lvDaftarTugas.Columns.Add("Tanggat Waktu", 120, HorizontalAlignment.Center);
                lvDaftarTugas.Columns.Add("Status", 100, HorizontalAlignment.Center);
            }
        }

        private void IsiDataTugas()
        {
            lvDaftarTugas.Items.Clear();

            ListViewItem t1 = new ListViewItem("Pemrograman Lanjut");
            t1.SubItems.Add("Project Dashboard WinForms");
            t1.SubItems.Add("30 Juni 2025");
            t1.SubItems.Add("Belum");

            ListViewItem t2 = new ListViewItem("Basis Data");
            t2.SubItems.Add("Normalisasi Tabel");
            t2.SubItems.Add("28 Juni 2025");
            t2.SubItems.Add("Sudah");

            ListViewItem t3 = new ListViewItem("Sistem Operasi");
            t3.SubItems.Add("Resume Scheduling");
            t3.SubItems.Add("25 Juni 2025");
            t3.SubItems.Add("Belum");

            lvDaftarTugas.Items.Add(t1);
            lvDaftarTugas.Items.Add(t2);
            lvDaftarTugas.Items.Add(t3);
        }

        private void btnKirimpresensi_Click(object sender, EventArgs e)
        {
            string kodeInput = txtKodepresensi.Text.Trim();

            // contoh kode aktif dari dosen
            string kodeAktif = "Ryv4";

            bool presensiDibuka = true; // nanti dari database

            if (!presensiDibuka)
            {
                MessageBox.Show("Presensi sudah ditutup");
                return;
            }

            if (kodeInput == "")
            {
                MessageBox.Show("Masukkan kode presensi!");
                return;
            }

            if (kodeInput == kodeAktif)
            {
                // SIMPAN KE DATABASE
                // InsertPresensi(NIM, Matkul, Tanggal);

                lblStatuspresensi.Text = "Anda sudah presensi !";
                lblStatuspresensi.ForeColor = Color.Green;

                btnKirimpresensi.Enabled = false;
                btnKirimpresensi.BackColor = Color.Gray;

                txtKodepresensi.Enabled = false;

                MessageBox.Show("Presensi berhasil!");
            }
            else
            {
                MessageBox.Show("Kode presensi salah!");
            }
        }

        void InisialisasiListViewRekapPresensi()
        {
            lvRekappresensi.View = View.Details;
            lvRekappresensi.FullRowSelect = true;
            lvRekappresensi.GridLines = true;
            lvRekappresensi.Columns.Clear();

            lvRekappresensi.Columns.Add("No", 40);
            lvRekappresensi.Columns.Add("Mata Kuliah", 150);
            lvRekappresensi.Columns.Add("Jumlah Hadir", 100);
            lvRekappresensi.Columns.Add("Total Pertemuan", 120);
            lvRekappresensi.Columns.Add("Status", 80);
        }


        void LoadRekapPresensi()
        {
            lvRekappresensi.Items.Clear();

            string[,] data =
            {
        { "Pemrograman Lanjut", "10", "14", "Aktif" },
        { "Basis Data", "12", "14", "Aktif" },
                { "Bahasa Inggris", "12", "14", "Aktif" },
                { "Matematika Diskrit", "12", "14", "Aktif" },
                { "Interaksi Manusia Dan Komputer ", "12", "14", "Aktif" },
                { "Jaringan Komputer", "12", "14", "Aktif" },
                { "Organisasi&Arsitektur Kom", "12", "14", "Aktif" },
                { "Multimedia", "12", "14", "Aktif" },
                { "Mikrokontroler", "12", "14", "Aktif" },
    };

            for (int i = 0; i < data.GetLength(0); i++)
            {
                ListViewItem item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(data[i, 0]);
                item.SubItems.Add(data[i, 1]);
                item.SubItems.Add(data[i, 2]);
                item.SubItems.Add(data[i, 3]);

                item.ForeColor = Color.DarkBlue;

                lvRekappresensi.Items.Add(item);
            }



        }

      
    }
}





