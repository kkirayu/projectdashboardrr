using projectdashboard.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projectdashboard
{



    public partial class FormKHS : Form
    {
       
        public FormKHS()
        {
            InitializeComponent();
        }

        public class KhsResponse
        {
            public bool success { get; set; }
            public double ips { get; set; }
            public int total_sks { get; set; }
            public double total_bobot { get; set; }
            public List<MataKuliahDto> data_mk { get; set; }
        }

        public class MataKuliahDto
        {
            public string kode_mk { get; set; }
            public string nama_mk { get; set; }
            public int sks { get; set; }
            public string nilai_huruf { get; set; }
            public double nilai_angka { get; set; }
        }

        public class ComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; } // ID Tahun Akademik dari database

            public override string ToString()
            {
                return Text;
            }
        }
        private void InisialisasilvwMatkul()
        {
            lvwMatkul.View = View.Details;
            lvwMatkul.FullRowSelect = true;
            lvwMatkul.GridLines = true;
            lvwMatkul.Scrollable = true;
            lvwMatkul.CheckBoxes = true;
            lvwMatkul.AutoResizeColumns(ColumnHeaderAutoResizeStyle.None);

            lvwMatkul.Columns.Add("Pilih", 50);
            lvwMatkul.Columns.Add("Kode", 80);
            lvwMatkul.Columns.Add("Mata Kuliah", 200);
            lvwMatkul.Columns.Add("SKS", 50);
        }



        private void lvwMatkul_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            HitungTotalSKS();
        }
        private void HitungTotalSKS()
        {
            int total = 0;

            foreach (ListViewItem item in lvwMatkul.Items)
            {
                if (item.Checked)
                {
                    int sks = int.Parse(item.SubItems[3].Text);
                    total += sks;
                }
            }

            lblTotalSKS.Text = total.ToString();
        }


        private void LoadDataMatkul()
        {
            lvwMatkul.Items.Clear();

            string[,] data = {
        {"MK001", "Mikrokontroler", "3"},
            {"MK002", "Pemrograman Lanjut", "3"},
            {"MK003", "Jaringan Komputer", "3"},
            {"MK004", "Matematika Diskrit", "2"},
            {"MK005", "Interaksi Manusia & Komputer", "3"},
            {"MK006", "Sistem Basis Data", "3"},
            {"MK007", "Bahasa Inggris", "2"},
            {"MK008", "Organisasi & Arsitektur Komputer", "3"},
            {"MK009", "Multimedia", "3"}
    };

            for (int i = 0; i < data.GetLength(0); i++)
            {
                ListViewItem item = new ListViewItem("");  // kolom checkbox
                item.SubItems.Add(data[i, 0]); // kode
                item.SubItems.Add(data[i, 1]); // nama
                item.SubItems.Add(data[i, 2]); // sks

                lvwMatkul.Items.Add(item);
            }
        }

        private void LoadDataRemidi()
        {
            // contoh data: nilai C
            string[,] dataRemidi = {
        {"MK004", "Matematika Diskrit", "C", "2"},
        {"MK007", "Bahasa Inggris", "C", "2"},
        {"MK002", "Pemrograman Lanjut", "C", "3"}
    };

            for (int i = 0; i < dataRemidi.GetLength(0); i++)
            {
                ListViewItem item = new ListViewItem("");
                item.SubItems.Add(dataRemidi[i, 0]);
                item.SubItems.Add(dataRemidi[i, 1]);
                item.SubItems.Add(dataRemidi[i, 2]);
                item.SubItems.Add(dataRemidi[i, 3]);


            }
        }


        private void InisialisasiListViewKHS()
        {
            listviewKHS.View = View.Details;
            listviewKHS.FullRowSelect = true;
            listviewKHS.GridLines = true;

            listviewKHS.Columns.Add("Kode", 80);
            listviewKHS.Columns.Add("Mata Kuliah", 200);
            listviewKHS.Columns.Add("SKS", 50);
            listviewKHS.Columns.Add("Nilai", 60);
            listviewKHS.Columns.Add("Bobot", 60);
            listviewKHS.Columns.Add("SKS x Bobot", 100);
        }
        private void LoadDataKHS()
        {
            listviewKHS.Items.Clear();

            // contoh data
            string[,] data = {
            {"MK001","Pemograman Lanjut","3","B"},
            {"MK004","Matematika Diskrit","2","A"},
            {"MK007","Bahasa Inggris","2","A"},
            {"MK008","Sistem Basis Data","2","A"},
            {"MK008","Jaringan Komputer","2","A"},
            {"MK008","Mikrontroler","2","A"},
        };

            int totalSKS = 0;
            double totalBobot = 0;

            for (int i = 0; i < data.GetLength(0); i++)
            {
                string kode = data[i, 0];
                string matkul = data[i, 1];
                int sks = int.Parse(data[i, 2]);
                string nilai = data[i, 3];

                double bobot = ConvertNilaiKeBobot(nilai);
                double kali = bobot * sks;

                totalSKS += sks;
                totalBobot += kali;

                ListViewItem item = new ListViewItem(kode);
                item.SubItems.Add(matkul);
                item.SubItems.Add(sks.ToString());
                item.SubItems.Add(nilai);
                item.SubItems.Add(bobot.ToString());
                item.SubItems.Add(kali.ToString());

                listviewKHS.Items.Add(item);
            }

            lblSKS.Text = totalSKS.ToString();
            lblTotalBobot.Text = totalBobot.ToString();
            lblIP.Text = (totalBobot / totalSKS).ToString("0.00");
        }
        private double ConvertNilaiKeBobot(string nilai)
        {
            switch (nilai)
            {
                case "A": return 4.0;
                case "B": return 3.0;
                case "C": return 2.0;
                case "D": return 1.0;
                default: return 0.0;
            }
        }
        private void InisialisasiTranskrip()
        {
            lvwTranskrip.View = View.Details;
            lvwTranskrip.FullRowSelect = true;
            lvwTranskrip.GridLines = true;
            lvwTranskrip.CheckBoxes = false;

            lvwTranskrip.Columns.Add("Kode", 80);
            lvwTranskrip.Columns.Add("Mata Kuliah", 200);
            lvwTranskrip.Columns.Add("SKS", 40);
            lvwTranskrip.Columns.Add("Nilai", 50);
            lvwTranskrip.Columns.Add("Bobot", 50);
            lvwTranskrip.Columns.Add("Kali", 70);
        }
        private double ConvertNilai(string nilai)
        {
            switch (nilai)
            {
                case "A": return 4.0;
                case "B": return 3.0;
                case "C": return 2.0;
                case "D": return 1.0;
                default: return 0.0;
            }
        }
        private void LoadDataTranskrip()
        {
            lvwTranskrip.Items.Clear();

            // contoh data (ini nanti diganti data database)
            string[,] data = {
        {"MK001","Algoritma","3","B"},
        {"MK004","Matematika Diskrit","2","A"},
        {"MK007","Bahasa Inggris","2","A"},
        {"MK009","Pemrograman Lanjut","3","A"}
    };

            int totalSKS = 0;
            double totalBobot = 0;

            for (int i = 0; i < data.GetLength(0); i++)
            {
                string kode = data[i, 0];
                string matkul = data[i, 1];
                int sks = int.Parse(data[i, 2]);
                string nilai = data[i, 3];

                double bobot = ConvertNilai(nilai);
                double kali = bobot * sks;

                totalSKS += sks;
                totalBobot += kali;

                ListViewItem item = new ListViewItem(kode);
                item.SubItems.Add(matkul);
                item.SubItems.Add(sks.ToString());
                item.SubItems.Add(nilai);
                item.SubItems.Add(bobot.ToString());
                item.SubItems.Add(kali.ToString());

                lvwTranskrip.Items.Add(item);
            }

            // tampilkan total
            lblSKStranskip.Text = totalSKS.ToString();
            lblbobottranskrip.Text = totalBobot.ToString("F2");
            lblIPtranskip.Text = (totalBobot / totalSKS).ToString("F2");
        }
        private void LoadDataMahasiswa()
        {
            lblNIMpengunduran.Text = "24.11.6240";
            lblnamapengunduran.Text = "Reva";
            lblprodipengunduran.Text = "Informatika";
            lblsemesterpengunduran.Text = "3";

            dtpTanggal.Value = DateTime.Today;
        }
        private void LoadIdentitasMahasiswa()
        {
            lblNIMcuti.Text = "24.11.6240";
            lblnamacuti.Text = "Reva";
            lblprodicuti.Text = "informatika";
            lblsemestercuti.Text = "3";
        }
        private void LoadIdentitasKHS()
        {
            lblNIM.Text = "24.11.6240";
            lblNama.Text = "Reva Dewi";
            lblProdi.Text = "Informatika";
            lblSmtAktif.Text = "3";
        }
        private void LoadIdentitasTranskrip()
        {
            lblNIMtranskip.Text = "24.11.6240";
            lblNamatranskip.Text = "Reva Dewi";
            lblProditranskip.Text = "Informatika";
        }















        private void btnKHS_Click(object sender, EventArgs e)
        {

            FormKHS f = new FormKHS();
            f.Show();
            this.Hide();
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

        private void btnMateri_Click(object sender, EventArgs e)
        {
            FormMateri f = new FormMateri();
            f.Show();
            this.Hide();
        }
        private void btnEditProfile_Click(object sender, EventArgs e)
        {

        }

        private void btnEditProfile_Click_1(object sender, EventArgs e)
        {
            Form_Edit_Profilee f = new Form_Edit_Profilee();
            f.Show();
            this.Hide();
        }

        private void lvwMatkul_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSimpanKRS_Click(object sender, EventArgs e)
        {
            int total = Convert.ToInt32(lblTotalSKS.Text);

            if (total == 0)
            {
                MessageBox.Show("Silakan pilih mata kuliah terlebih dahulu!",
                                "Peringatan",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (total > 24)
            {
                MessageBox.Show("Total SKS melebihi batas maksimum!",
                                "Gagal",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("KRS berhasil disimpan\nTotal SKS: " + total,
                            "Sukses",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void panelKHS_Paint(object sender, PaintEventArgs e)
        {



        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSubmitPengunduran_Click(object sender, EventArgs e)
        {
            
        }

        private void btnUploadsurat_Click(object sender, EventArgs e)
        {
           
           
        }

        private void panelpengundurandiri_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSubmitcuti_Click(object sender, EventArgs e)
        {
            string tahun = cmbtahunajaran.Text;
            string semester = cmbsemestercuti.Text;
            string alasan = rtbAlasanCuti.Text;
            string file = lblFileName.Text;

            if (tahun == "" || semester == "" || alasan == "")
            {
                MessageBox.Show("Semua field wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Pengajuan cuti berhasil dikirim!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void btnUnggahfile_Click_1(object sender, EventArgs e)
        {
            
        }



        private void btnTampilankhs_Click(object sender, EventArgs e)
        {
            isKHSActive = true;

            panelpengisianKHS.Visible = true;
            panelpengisianKRS.Visible = false;

            LoadDataKHS();

        }



        private void btnTampilkankrs_Click(object sender, EventArgs e)
        {
            isKHSActive = false;

            panelpengisianKRS.Visible = true;
            panelpengisianKHS.Visible = false;
        }

        private void lvwTranskrip_SelectedIndexChanged(object sender, EventArgs e)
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

        private void btnSubmitcuti_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(filePathCuti))
            {
                MessageBox.Show("Upload surat cuti dulu.");
                return;
            }

            string folderTujuan = Application.StartupPath + @"\SuratCuti\";

            if (!Directory.Exists(folderTujuan))
            {
                Directory.CreateDirectory(folderTujuan);
            }

            string namaFile = Path.GetFileName(filePathCuti);
            string pathBaru = Path.Combine(folderTujuan, namaFile);

            File.Copy(filePathCuti, pathBaru, true);

            MessageBox.Show("Cuti berhasil disubmit!");
        }

        private void lblFileNamecuti_Click(object sender, EventArgs e)
        {
            string pathToOpen = "";

            if (!string.IsNullOrEmpty(filePathCutiSaved))
                pathToOpen = filePathCutiSaved;
            else
                pathToOpen = filePathCuti;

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

        private void lblFileName_Click(object sender, EventArgs e)
        {
            string pathToOpen = "";

            if (!string.IsNullOrEmpty(filePathSuratSaved))
                pathToOpen = filePathSuratSaved;
            else
                pathToOpen = filePathSurat;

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

        private void lblNIMpengunduran_Click(object sender, EventArgs e)
        {

        }

        private void btnprinttranskip_Click(object sender, EventArgs e)
        {
            if (lvwTranskrip.Items.Count == 0)
            {
                MessageBox.Show("Data transkrip masih kosong!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel File (*.xls)|*.xls";
            sfd.FileName = "Transkrip_Nilai.xls";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    // ===== HEADER =====
                    sw.WriteLine("TRANSKRIP NILAI");
                    sw.WriteLine("");

                    sw.WriteLine("NIM\t:\t24.11.6240\t\tNama\t:\tReva Dewi");
                    sw.WriteLine("Prodi\t:\tInformatika");
                    sw.WriteLine("");

                    // ===== JUDUL TABEL =====
                    sw.WriteLine("Kode\tMata Kuliah\tSKS\tNilai\tBobot\tSKS x Bobot");

                    int totalSKS = 0;
                    int totalBobot = 0;

                    foreach (ListViewItem item in lvwTranskrip.Items)
                    {
                        int sks = int.Parse(item.SubItems[2].Text);
                        int kali = int.Parse(item.SubItems[5].Text);

                        totalSKS += sks;
                        totalBobot += kali;

                        sw.WriteLine(
                            item.SubItems[0].Text + "\t" +
                            item.SubItems[1].Text + "\t" +
                            item.SubItems[2].Text + "\t" +
                            item.SubItems[3].Text + "\t" +
                            item.SubItems[4].Text + "\t" +
                            item.SubItems[5].Text
                        );
                    }

                    double ipk = totalSKS == 0 ? 0 : (double)totalBobot / totalSKS;

                    // ===== FOOTER =====
                    sw.WriteLine("");
                    sw.WriteLine("Total SKS\t" + totalSKS);
                    sw.WriteLine("Total Bobot\t" + totalBobot);
                    sw.WriteLine("IPK\t" + ipk.ToString("0.00"));
                }

                MessageBox.Show("Transkrip Nilai berhasil dicetak!", "Sukses",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int y = 50;
            Font fontJudul = new Font("Arial", 14, FontStyle.Bold);
            Font font = new Font("Arial", 10);

            // Judul
            e.Graphics.DrawString("KARTU HASIL STUDI", fontJudul, Brushes.Black, 250, y);
            y += 40;

            // Identitas
            e.Graphics.DrawString("Prodi : Informatika", font, Brushes.Black, 50, y);
            y += 20;
            e.Graphics.DrawString("Nama  : Reva", font, Brushes.Black, 50, y);
            y += 20;
            e.Graphics.DrawString("Semester Aktif : 3", font, Brushes.Black, 50, y);
            y += 30;

            // Header kolom dari ListView
            int x = 50;
            foreach (ColumnHeader col in lvwTranskrip.Columns)
            {
                e.Graphics.DrawString(col.Text, font, Brushes.Black, x, y);
                x += col.Width;
            }
            y += 20;

            // Isi data dari ListView
            foreach (ListViewItem item in lvwTranskrip.Items)
            {
                x = 50;

                // Kolom pertama
                e.Graphics.DrawString(item.Text, font, Brushes.Black, x, y);
                x += lvwTranskrip.Columns[0].Width;

                // SubItem lainnya
                for (int i = 1; i < item.SubItems.Count; i++)
                {
                    e.Graphics.DrawString(
                        item.SubItems[i].Text,
                        font,
                        Brushes.Black,
                        x,
                        y
                    );
                    x += lvwTranskrip.Columns[i].Width;
                }
                y += 20;
            }

            // Footer
            y += 30;
            e.Graphics.DrawString("Total SKS   : 10", font, Brushes.Black, 50, y);
            y += 20;
            e.Graphics.DrawString("Total Bobot : 37.00", font, Brushes.Black, 50, y);
            y += 20;
            e.Graphics.DrawString("IP Semester : 3.70", font, Brushes.Black, 50, y);
        }

        private void btnPrintKHS_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel File|*.xls";
            sfd.FileName = "KHS.xls";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    // Judul
                    sw.WriteLine("KARTU HASIL STUDI");
                    sw.WriteLine("NIM\t24.11.6240");
                    sw.WriteLine("Nama\tReva Dewi");
                    sw.WriteLine("");

                    // Header
                    sw.WriteLine("Kode\tMata Kuliah\tSKS\tNilai\tBobot\tSKS x Bobot");

                    // ISI LISTVIEW
                    foreach (ListViewItem item in listviewKHS.Items)
                    {
                        sw.WriteLine(
                            item.SubItems[0].Text + "\t" +
                            item.SubItems[1].Text + "\t" +
                            item.SubItems[2].Text + "\t" +
                            item.SubItems[3].Text + "\t" +
                            item.SubItems[4].Text + "\t" +
                            item.SubItems[5].Text
                        );
                    }

                    sw.WriteLine("");
                    sw.WriteLine("Total SKS\t13");
                    sw.WriteLine("IP Semester\t3.77");
                }

                MessageBox.Show("File Excel berhasil dibuat!");
            }
        }

        private void printDocument2_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            Font fontTitle = new Font("Arial", 14, FontStyle.Bold);
            Font fontHeader = new Font("Arial", 10, FontStyle.Bold);
            Font fontText = new Font("Arial", 10);

            int startX = 50;
            int startY = 50;
            int offsetY = 25;

            // ===== JUDUL =====
            g.DrawString("KARTU HASIL STUDI (KHS)", fontTitle, Brushes.Black, startX + 200, startY);
            startY += 40;

            // ===== IDENTITAS =====
            g.DrawString("NIM", fontText, Brushes.Black, startX, startY);
            g.DrawString(": " + lblNIM.Text, fontText, Brushes.Black, startX + 80, startY);

            g.DrawString("Nama", fontText, Brushes.Black, startX + 350, startY);
            g.DrawString(": " + lblNama.Text, fontText, Brushes.Black, startX + 430, startY);

            startY += offsetY;

            g.DrawString("Prodi", fontText, Brushes.Black, startX, startY);
            g.DrawString(": " + lblProdi.Text, fontText, Brushes.Black, startX + 80, startY);

            g.DrawString("Semester Aktif", fontText, Brushes.Black, startX + 350, startY);
            g.DrawString(": " + lblSmtAktif.Text, fontText, Brushes.Black, startX + 480, startY);

            startY += 40;

            // ===== HEADER TABEL =====
            int[] colWidth = { 80, 200, 50, 60, 60, 90 };
            string[] headers = { "Kode", "Mata Kuliah", "SKS", "Nilai", "Bobot", "SKS x Bobot" };

            int x = startX;
            for (int i = 0; i < headers.Length; i++)
            {
                g.DrawRectangle(Pens.Black, x, startY, colWidth[i], 30);
                g.DrawString(headers[i], fontHeader, Brushes.Black, x + 5, startY + 7);
                x += colWidth[i];
            }

            startY += 30;

            // ===== ISI LISTVIEW =====
            foreach (ListViewItem item in lvwTranskrip.Items)
            {
                x = startX;

                for (int i = 0; i < item.SubItems.Count; i++)
                {
                    g.DrawRectangle(Pens.Black, x, startY, colWidth[i], 25);
                    g.DrawString(item.SubItems[i].Text, fontText, Brushes.Black, x + 5, startY + 5);
                    x += colWidth[i];
                }

                startY += 25;
            }

            startY += 30;

            // ===== TOTAL =====
            g.DrawString("Total SKS", fontText, Brushes.Black, startX, startY);
            g.DrawString(": " + lblTotalSKS.Text, fontText, Brushes.Black, startX + 100, startY);

            startY += offsetY;

            g.DrawString("Total Bobot", fontText, Brushes.Black, startX, startY);
            g.DrawString(": " + lblTotalBobot.Text, fontText, Brushes.Black, startX + 100, startY);

            startY += offsetY;

            g.DrawString("IP Semester", fontText, Brushes.Black, startX, startY);
            g.DrawString(": " + lblIP.Text, fontText, Brushes.Black, startX + 100, startY);
        }

        private void btnTampilkanKHS_Click(object sender, EventArgs e)
        {

        }

        private void FormKHS_Load(object sender, EventArgs e)
        {
            // Tampilkan identitas dari Session saat form diload
            lblNama.Text = Session.Nama;
            lblNIM.Text = Session.NIM;
            lblProdi.Text = Session.Prodi;

            // Setup ListView Columns (Jika belum diset di Designer)
            // Asumsi ListView sudah ada di designer dengan nama listviewKHS
            if (listviewKHS.Columns.Count == 0)
            {
                listviewKHS.View = View.Details;
                listviewKHS.Columns.Add("No", 30);
                listviewKHS.Columns.Add("Kode MK", 80);
                listviewKHS.Columns.Add("Mata Kuliah", 200);
                listviewKHS.Columns.Add("SKS", 50);
                listviewKHS.Columns.Add("Nilai", 50);
                listviewKHS.Columns.Add("Bobot", 50);
            }

            // Populate ComboBox Tahun Akademik (Manual atau via API)
            // Idealnya via API: /api/tahun-akademik
            cmbtahun.Items.Clear();
            cmbtahun.Items.Add(new ComboBoxItem { Text = "2024/2025 Ganjil", Value = 1 }); // Value sesuaikan DB
            cmbtahun.Items.Add(new ComboBoxItem { Text = "2024/2025 Genap", Value = 2 });
            cmbtahun.SelectedIndex = 0;
        }

    }
}

