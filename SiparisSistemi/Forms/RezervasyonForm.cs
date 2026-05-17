using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using SiparisSistemi.Database;

namespace SiparisSistemi.Forms
{
    public partial class RezervasyonForm : Form
    {
        private DataGridView dgvRezervasyonlar = null!;
        private ComboBox cmbMasa = null!;
        private TextBox txtMusteriAdi = null!, txtTelefon = null!;
        private DateTimePicker dtpTarih = null!;
        private Button btnEkle = null!, btnSil = null!;
        private int secilenRezervasyonID = 0;

        public RezervasyonForm()
        {
            InitializeComponent();
            MasalariYukle();
            RezervasyonlariListele();
        }

        private void InitializeComponent()
        {
            this.Text = "Rezervasyon Yonetimi";
            this.Size = new Size(850, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 250);
            this.Font = new Font("Segoe UI", 9);

            var lblMasa = new Label() { Text = "Masa Secimi:", Location = new Point(20, 25), AutoSize = true };
            cmbMasa = new ComboBox() { Location = new Point(100, 22), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblMusteri = new Label() { Text = "Musteri Adi:", Location = new Point(20, 65), AutoSize = true };
            txtMusteriAdi = new TextBox() { Location = new Point(100, 62), Width = 150 };

            var lblTelefon = new Label() { Text = "Telefon:", Location = new Point(20, 105), AutoSize = true };
            txtTelefon = new TextBox() { Location = new Point(100, 102), Width = 150 };

            var lblTarih = new Label() { Text = "Tarih/Saat:", Location = new Point(20, 145), AutoSize = true };
            dtpTarih = new DateTimePicker() { Location = new Point(100, 142), Width = 150, Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm" };

            btnEkle = new Button() { Text = "Rezerve Et", Location = new Point(20, 185), Width = 110, Height = 30, BackColor = Color.FromArgb(76, 175, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.Click += BtnEkle_Click;

            btnSil = new Button() { Text = "Iptal Et", Location = new Point(140, 185), Width = 110, Height = 30, BackColor = Color.FromArgb(244, 67, 54), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;

            dgvRezervasyonlar = new DataGridView()
            {
                Location = new Point(280, 22), Size = new Size(530, 400),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };
            dgvRezervasyonlar.CellClick += DgvRezervasyonlar_CellClick;

            this.Controls.AddRange(new Control[] { lblMasa, lblMusteri, lblTelefon, lblTarih, cmbMasa, txtMusteriAdi, txtTelefon, dtpTarih, btnEkle, btnSil, dgvRezervasyonlar });
        }

        private void MasalariYukle()
        {
            // Rezervasyon oluşturulurken seçilecek masaları combobox'a yükler
            cmbMasa.DataSource = DatabaseHelper.GetData("SELECT MasaID, MasaNo FROM Masalar");
            cmbMasa.DisplayMember = "MasaNo";
            cmbMasa.ValueMember = "MasaID";
        }

        private void RezervasyonlariListele()
        {
            // Mevcut tüm rezervasyonları masa adıyla birleştirerek (INNER JOIN) en yeniler üstte olacak şekilde getirir
            string q = @"SELECT r.RezervasyonID, m.MasaNo, r.MusteriAdi, r.Telefon, r.Tarih 
                         FROM Rezervasyonlar r INNER JOIN Masalar m ON r.MasaID = m.MasaID ORDER BY r.Tarih DESC";
            dgvRezervasyonlar.DataSource = DatabaseHelper.GetData(q);
            
            // Gizli ID kolonu
            if (dgvRezervasyonlar.Columns["RezervasyonID"] != null) dgvRezervasyonlar.Columns["RezervasyonID"].Visible = false;
        }

        // Giriş alanlarını temizler ve varsayılan duruma getirir
        private void Temizle() { txtMusteriAdi.Clear(); txtTelefon.Clear(); dtpTarih.Value = DateTime.Now; secilenRezervasyonID = 0; }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            // Form alanlarının boş olup olmadığı denetlenir
            if (string.IsNullOrWhiteSpace(txtMusteriAdi.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text) || cmbMasa.SelectedValue == null) { MessageBox.Show("Tum alanlari doldurunuz!"); return; }

            // Yeni rezervasyon kaydı eklenir
            int s = DatabaseHelper.ExecuteNonQuery("INSERT INTO Rezervasyonlar (MasaID, MusteriAdi, Telefon, Tarih) VALUES (@M, @A, @T, @D)",
                new SqliteParameter[] { new SqliteParameter("@M", cmbMasa.SelectedValue), new SqliteParameter("@A", txtMusteriAdi.Text), new SqliteParameter("@T", txtTelefon.Text), new SqliteParameter("@D", dtpTarih.Value) });

            if (s > 0)
            {
                // Rezervasyon yapıldığında masanın durumu "Rezerve" (2) olarak güncellenir
                // Sadece masa durumu boş (0) ise rezerve edilir (doluysa dokunulmaz)
                DatabaseHelper.ExecuteNonQuery("UPDATE Masalar SET Durum = 2 WHERE MasaID = @M AND Durum = 0", new SqliteParameter[] { new SqliteParameter("@M", cmbMasa.SelectedValue) });
                MessageBox.Show("Rezervasyon eklendi.");
                RezervasyonlariListele(); Temizle();
            }
        }

        private void DgvRezervasyonlar_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            // Datagridview üzerinden satıra tıklandığında bilgileri form alanlarına çeker
            if (e.RowIndex >= 0)
            {
                var row = dgvRezervasyonlar.Rows[e.RowIndex];
                secilenRezervasyonID = Convert.ToInt32(row.Cells["RezervasyonID"].Value);
                txtMusteriAdi.Text = row.Cells["MusteriAdi"].Value.ToString();
                txtTelefon.Text = row.Cells["Telefon"].Value.ToString();
                dtpTarih.Value = Convert.ToDateTime(row.Cells["Tarih"].Value);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            // Silinecek kayıt kontrolü
            if (secilenRezervasyonID == 0) { MessageBox.Show("Iptal edilecek rezervasyonu seciniz."); return; }

            // İptal onayı
            if (MessageBox.Show("Rezervasyonu iptal et?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Silmeden önce, rezervasyon yapılan masanın ID'sini öğreniyoruz (masayı tekrar boş yapmak için)
                object? mID = DatabaseHelper.ExecuteScalar("SELECT MasaID FROM Rezervasyonlar WHERE RezervasyonID = @R", new SqliteParameter[] { new SqliteParameter("@R", secilenRezervasyonID) });
                
                // Rezervasyon veritabanından silinir
                int s = DatabaseHelper.ExecuteNonQuery("DELETE FROM Rezervasyonlar WHERE RezervasyonID = @R", new SqliteParameter[] { new SqliteParameter("@R", secilenRezervasyonID) });
                if (s > 0)
                {
                    // Masanın durumunu tekrar "Boş" (0) olarak güncelliyoruz
                    if (mID != null && mID != DBNull.Value) DatabaseHelper.ExecuteNonQuery("UPDATE Masalar SET Durum = 0 WHERE MasaID = @M", new SqliteParameter[] { new SqliteParameter("@M", mID) });
                    MessageBox.Show("Rezervasyon iptal edildi.");
                    RezervasyonlariListele(); Temizle();
                }
            }
        }
    }
}
