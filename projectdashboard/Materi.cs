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
using System.Diagnostics;



namespace projectdashboard
{
    public partial class FormMateri : Form
    {

        string filePath = "";
        bool sudahUpload = false;
        string fileTugasDosenPath = Application.StartupPath + @"\TugasDosen\file_tugas.pdf";
        string filePathtugas = "";
        string filePathtugasSaved = "";





        public FormMateri()
        {
            InitializeComponent();

            //InisialisasiListViewMateri();
            //MateriLoad();
            InisialisasiListViewTugas();
            LoadDataTugas();
            SembunyikanPanelDetail();
            //TampilkanPanelDetail();

            InisialisasiComboBox();
            InisialisasiListViewMateri();
            SembunyikanPanelDetailTugas(); // Sembunyikan panel tugas

          







            //InisialisasiListViewTugas();


            //PanelKonfirmasiUpload.Visible = false;

        }


        private void btnMateri_Click(object sender, EventArgs e)
        {
            FormMateri f = new FormMateri();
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

        private void btnKHS_Click(object sender, EventArgs e)
        {
            FormKHS f = new FormKHS();
            f.Show();
            this.Hide();
        }
        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            FormEditProfile f = new FormEditProfile();
            f.Show();
            this.Hide();
        }

        private void btnEditProfile_Click_1(object sender, EventArgs e)
        {
            Form_Edit_Profilee f = new Form_Edit_Profilee();
            f.Show();
            this.Hide();
        }

        private void lvwMateri_SelectedIndexChanged(object sender, EventArgs e)
        {

        }




        private void btnMaterii_Click(object sender, EventArgs e)
        {

        }

        private void btnTugasmateri_Click(object sender, EventArgs e)
        {

        }
        private void InisialisasiListViewTugas()
        {
            lvTugas.View = View.Details;
            lvTugas.FullRowSelect = true;
            lvTugas.GridLines = true;
            lvTugas.Scrollable = true;

            lvTugas.Columns.Clear();
            lvTugas.Columns.Add("ID", 0);
            lvTugas.Columns.Add("Mata Kuliah", 150);
            lvTugas.Columns.Add("Judul Tugas", 200);
            lvTugas.Columns.Add("Deadline", 120);
            lvTugas.Columns.Add("Status", 100);
            lvTugas.Columns.Add("Lihat Detail", 80);

            lvTugas.Click += new EventHandler(lvwTugas_Click);
        }

        private void LoadDataTugas()
        {
            lvTugas.Items.Clear();

            string[,] data = {
        {"T001", "Pemrograman Dasar", "Tugas Array dan Looping", "25/12/2024", "Belum", "Buka"},
        {"T002", "Basis Data", "Design Database", "20/12/2024", "Sudah", "Buka"},
        {"T003", "Matematika Diskrit", "Soal Logika", "30/12/2024", "Belum", "Buka"}
    };

            for (int i = 0; i < data.GetLength(0); i++)
            {
                ListViewItem item = new ListViewItem(data[i, 0]);
                item.SubItems.Add(data[i, 1]);
                item.SubItems.Add(data[i, 2]);
                item.SubItems.Add(data[i, 3]);
                item.SubItems.Add(data[i, 4]);
                item.SubItems.Add(data[i, 5]);
                lvTugas.Items.Add(item);
            }
        }

        private void lvwTugas_Click(object sender, EventArgs e)
        {
            if (lvTugas.SelectedItems.Count > 0)
            {
                if (lvTugas.SelectedItems[0].SubItems[5].Bounds.Contains(lvTugas.PointToClient(Cursor.Position)))
                {
                    ListViewItem selectedItem = lvTugas.SelectedItems[0];
                    string mataKuliah = selectedItem.SubItems[1].Text;
                    string judulTugas = selectedItem.SubItems[2].Text;
                    string deadline = selectedItem.SubItems[3].Text;
                    string status = selectedItem.SubItems[4].Text;

                    TampilkanDetailTugas(mataKuliah, judulTugas, deadline, status);
                }
            }
        }

        private void TampilkanDetailTugas(string mataKuliah, string judul, string deadline, string status)
        {
            lblMatkul.Text = mataKuliah;
            lblJudul.Text = judul;
            lblDeadline.Text = deadline;
            lblStatusUpload.Text = status;
            lblNamaFile.Text = "file_tugas.pdf";
            lblFileserahkan.Text = "-";
            panelDetailTugas.Visible = true;
        }

        private void SembunyikanPanelDetail()
        {
            panelDetailTugas.Visible = false;
        }

       
        


        // MATERIIIIIIIIIIIIIIIIIIIIIIIII

        private void InisialisasiComboBox()
        {
            cmbMatkul.Items.Clear();
            cmbMatkul.Items.Add("Pemrograman Dasar");
            cmbMatkul.Items.Add("Basis Data");
            cmbMatkul.Items.Add("Matematika Diskrit");
            cmbMatkul.Items.Add("Jaringan Komputer");
            cmbMatkul.SelectedIndex = 0;
        }

        private void InisialisasiListViewMateri()
        {
            lvMateri.View = View.Details;
            lvMateri.FullRowSelect = true;
            lvMateri.GridLines = true;
            lvMateri.Scrollable = true;

            lvMateri.Columns.Clear();
            lvMateri.Columns.Add("ID", 0);
            lvMateri.Columns.Add("Judul Materi", 250);
            lvMateri.Columns.Add("Nama File", 200);
            lvMateri.Columns.Add("Tanggal Upload", 120);
            lvMateri.Columns.Add("Download", 100);

            lvMateri.Click += new EventHandler(lvMateri_Click);
        }

        

        private void LoadDataMateri(string mataKuliah)
        {
            lvMateri.Items.Clear();

            string[,] data = GetDataMateriByMatkul(mataKuliah);

            for (int i = 0; i < data.GetLength(0); i++)
            {
                ListViewItem item = new ListViewItem(data[i, 0]);
                item.SubItems.Add(data[i, 1]);
                item.SubItems.Add(data[i, 2]);
                item.SubItems.Add(data[i, 3]);
                item.SubItems.Add("📥 Download");
                lvMateri.Items.Add(item);
            }
        }
        private void FormMateri_Load(object sender, EventArgs e)
        {
            lblNamaFile.Text = "file_tugas.pdf";

            // warna link
            lblNamaFile.ForeColor = Color.FromArgb(0, 102, 204);

            // efek link
            lblNamaFile.Cursor = Cursors.Hand;
            lblNamaFile.Font = new Font(lblNamaFile.Font, FontStyle.Underline);
        }
        private void lblNamaFile_MouseEnter(object sender, EventArgs e)
        {
            lblNamaFile.ForeColor = Color.FromArgb(0, 76, 153); // lebih gelap
        }

        private void lblNamaFile_MouseLeave(object sender, EventArgs e)
        {
            lblNamaFile.ForeColor = Color.FromArgb(0, 102, 204); // normal
        }



        private string[,] GetDataMateriByMatkul(string mataKuliah)
        {
            switch (mataKuliah)
            {
                case "Pemrograman Dasar":
                    return new string[,] {
                        {"M001", "Pengenalan C# dan .NET", "pengenalan-csharp.pdf", "01/12/2024"},
                        {"M002", "Struktur Kontrol Program", "struktur-kontrol.pdf", "05/12/2024"},
                        {"M003", "Array dan Collection", "array-collection.pdf", "10/12/2024"}
                    };

                case "Basis Data":
                    return new string[,] {
                        {"M004", "Konsep Database Relasional", "konsep-database.pdf", "02/12/2024"},
                        {"M005", "SQL Dasar", "sql-dasar.pdf", "06/12/2024"},
                        {"M006", "Normalisasi Database", "normalisasi.pdf", "11/12/2024"}
                    };

                case "Matematika Diskrit":
                    return new string[,] {
                        {"M007", "Teori Himpunan", "teori-himpunan.pdf", "03/12/2024"},
                        {"M008", "Logika Matematika", "logika-matematika.pdf", "07/12/2024"},
                        {"M009", "Graf dan Tree", "graf-tree.pdf", "12/12/2024"}
                    };

                default:
                    return new string[,] {
                        {"M010", "Materi Umum", "materi-umum.pdf", "01/12/2024"}
                    };
            }
        }

        private void lvMateri_Click(object sender, EventArgs e)
        {
            if (lvMateri.SelectedItems.Count > 0)
            {
                if (lvMateri.SelectedItems[0].SubItems[4].Bounds.Contains(lvMateri.PointToClient(Cursor.Position)))
                {
                    ListViewItem selectedItem = lvMateri.SelectedItems[0];
                    string judulMateri = selectedItem.SubItems[1].Text;
                    string namaFile = selectedItem.SubItems[2].Text;

                    DownloadMateri(judulMateri, namaFile);
                }
            }
        }

        private void DownloadMateri(string judulMateri, string namaFile)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.FileName = namaFile;
                saveDialog.Filter = "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*";
                saveDialog.Title = $"Download Materi: {judulMateri}";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(saveDialog.FileName, $"Ini adalah konten materi: {judulMateri}");
                    MessageBox.Show($"Materi '{judulMateri}' berhasil didownload!\nFile: {Path.GetFileName(saveDialog.FileName)}",
                                  "Download Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error download: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SembunyikanPanelDetailTugas()
        {
            if (panelDetailTugas != null)
                panelDetailTugas.Visible = false;
        }

        private void btnTampilkanMateri_Click(object sender, EventArgs e)
        {
            string mataKuliah = cmbMatkul.SelectedItem.ToString();
            LoadDataMateri(mataKuliah);
        }

        private void panelDetailTugas_Paint(object sender, PaintEventArgs e)
        {

        }

     
        private void btnPilihFile_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "PDF Files (*.pdf)|*.pdf";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                filePathtugas = ofd.FileName;

                lblFileserahkan.Text = Path.GetFileName(filePathtugas);
                   lblFileserahkan.ForeColor = Color.Blue;
                lblFileserahkan.Cursor = Cursors.Hand;
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show("Silakan pilih file terlebih dahulu!",
                                "Peringatan",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                lblStatusUpload.Text = "Anda belum mengirim tugas";
                lblStatusUpload.ForeColor = Color.Red;
                return;
            }

            // SIMULASI UPLOAD BERHASIL
            sudahUpload = true;

            lblStatusUpload.Text = "Anda sudah mengirim tugas";
            lblStatusUpload.ForeColor = Color.Green;

            MessageBox.Show("Tugas berhasil dikirim!",
                            "Sukses",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            filePath = ""; 
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {// Tampilkan Form Login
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

        private void lblNamaFile_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(Application.StartupPath, "file_tugas", "file_tugas.pdf");

            if (File.Exists(path))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox.Show("File tidak ditemukan!");
            }
        }
           

        
        private void FormTugas_Load(object sender, EventArgs e)
        {
            lblNamaFile.Text = "file_tugas.pdf";
            lblNamaFile.ForeColor = Color.Blue;
            lblNamaFile.Cursor = Cursors.Hand;
        }

        private void lblFileserahkan_Click(object sender, EventArgs e)
        {
            string pathToOpen = "";

            if (!string.IsNullOrEmpty(filePathtugasSaved))
                pathToOpen = filePathtugasSaved;
            else
                pathToOpen = filePathtugas;

            if (File.Exists(pathToOpen))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = pathToOpen,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox.Show("File tidak ditemukan.");
            }
        }
    }
}

