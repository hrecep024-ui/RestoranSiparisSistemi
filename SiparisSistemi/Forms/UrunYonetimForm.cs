using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using SiparisSistemi.Database;

namespace SiparisSistemi.Forms
{
    public partial class UrunYonetimForm : Form
    {
        private DataGridView dgvUrunler = null!;
        private TextBox txtUrunAdi = null!, txtFiyat = null!;
        private ComboBox cmbKategori = null!;
        private Button btnEkle = null!, btnGuncelle = null!, btnSil = null!, btnTemizle = null!;
        private int secilenUrunID = 0;

        public UrunYonetimForm()
        {
            InitializeComponent();
            UrunleriListele();
        }

        private void InitializeComponent()
        {
            this.Text = "Urun Yonetimi";
            this.Size = new Size(850, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 250);
            this.Font = new Font("Segoe UI", 9);

            var lblAdi = new Label() { Text = "Urun Adi:", Location = new Point(20, 25), AutoSize = true };
            txtUrunAdi = new TextBox() { Location = new Point(110, 22), Width = 160 };

            var lblKat = new Label() { Text = "Kategori:", Location = new Point(20, 60), AutoSize = true };
            cmbKategori = new ComboBox() { Location = new Point(110, 57), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbKategori.Items.AddRange(new string[] { "Yemek", "Icecek", "Tatli" });
            cmbKategori.SelectedIndex = 0;

            var lblFiyat = new Label() { Text = "Fiyat:", Location = new Point(20, 95), AutoSize = true };
            txtFiyat = new TextBox() { Location = new Point(110, 92), Width = 160 };

            btnEkle = new Button() { Text = "Ekle", Location = new Point(20, 135), Width = 75, Height = 30, BackColor = Color.FromArgb(76, 175, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.Click += BtnEkle_Click;

            btnGuncelle = new Button() { Text = "Guncelle", Location = new Point(105, 135), Width = 80, Height = 30, BackColor = Color.FromArgb(33, 150, 243), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.Click += BtnGuncelle_Click;

            btnSil = new Button() { Text = "Sil", Location = new Point(195, 135), Width = 75, Height = 30, BackColor = Color.FromArgb(244, 67, 54), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;

            btnTemizle = new Button() { Text = "Temizle", Location = new Point(20, 175), Width = 250, Height = 28, BackColor = Color.FromArgb(158, 158, 158), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Click += (s, e) => Temizle();

            dgvUrunler = new DataGridView()
            {
                Location = new Point(300, 22), Size = new Size(520, 440),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };
            dgvUrunler.CellClick += DgvUrunler_CellClick;

            this.Controls.AddRange(new Control[] { lblAdi, txtUrunAdi, lblKat, cmbKategori, lblFiyat, txtFiyat, btnEkle, btnGuncelle, btnSil, btnTemizle, dgvUrunler });
        }

        private void UrunleriListele()
        {
            // Veritabanından mevcut ürünleri kategori ve adına göre sıralayarak çeker
            dgvUrunler.DataSource = DatabaseHelper.GetData("SELECT UrunID, UrunAdi, Kategori, Fiyat FROM Urunler ORDER BY Kategori, UrunAdi");
            
            // Kullanıcının ID kolonunu görmesine gerek olmadığı için gizlenir
            if (dgvUrunler.Columns["UrunID"] != null) dgvUrunler.Columns["UrunID"].Visible = false;
        }

        // Formdaki metin kutularını ve seçim alanlarını varsayılan hale getirir
        private void Temizle() { txtUrunAdi.Clear(); txtFiyat.Clear(); cmbKategori.SelectedIndex = 0; secilenUrunID = 0; txtUrunAdi.Focus(); }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            // Boş giriş kontrolleri
            if (string.IsNullOrWhiteSpace(txtUrunAdi.Text) || string.IsNullOrWhiteSpace(txtFiyat.Text)) { MessageBox.Show("Urun adi ve fiyat bos gecilemez!"); return; }
            if (!decimal.TryParse(txtFiyat.Text, out decimal fiyat) || fiyat <= 0) { MessageBox.Show("Gecerli bir fiyat giriniz!"); return; }

            // Ürünü veritabanına ekleme işlemi (Parametreli sorgu ile SQL Injection engellenir)
            int s = DatabaseHelper.ExecuteNonQuery("INSERT INTO Urunler (UrunAdi, Kategori, Fiyat) VALUES (@A, @K, @F)",
                new SqliteParameter[] { new SqliteParameter("@A", txtUrunAdi.Text), new SqliteParameter("@K", cmbKategori.SelectedItem!.ToString()), new SqliteParameter("@F", fiyat) });
                
            // Başarılıysa listeyi yenile ve formu temizle
            if (s > 0) { MessageBox.Show("Urun eklendi."); UrunleriListele(); Temizle(); }
        }

        private void DgvUrunler_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            // Tıklanan satır indeksinin geçerli olup olmadığını kontrol eder (Başlık satırı tıklanmamış olmalı)
            if (e.RowIndex >= 0)
            {
                // İlgili satırdaki verileri okuyup güncelleme formundaki alanlara doldurur
                var row = dgvUrunler.Rows[e.RowIndex];
                secilenUrunID = Convert.ToInt32(row.Cells["UrunID"].Value);
                txtUrunAdi.Text = row.Cells["UrunAdi"].Value.ToString();
                cmbKategori.SelectedItem = row.Cells["Kategori"].Value.ToString();
                txtFiyat.Text = row.Cells["Fiyat"].Value.ToString();
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            // Listeden ürün seçilip seçilmediğini kontrol et
            if (secilenUrunID == 0) { MessageBox.Show("Guncellenecek urunu secin."); return; }
            // Fiyat bilgisinin doğruluğunu kontrol et
            if (!decimal.TryParse(txtFiyat.Text, out decimal fiyat) || fiyat <= 0) { MessageBox.Show("Gecerli fiyat giriniz!"); return; }

            // Ürünü güncelleme sorgusu
            int s = DatabaseHelper.ExecuteNonQuery("UPDATE Urunler SET UrunAdi = @A, Kategori = @K, Fiyat = @F WHERE UrunID = @ID",
                new SqliteParameter[] { new SqliteParameter("@A", txtUrunAdi.Text), new SqliteParameter("@K", cmbKategori.SelectedItem!.ToString()), new SqliteParameter("@F", fiyat), new SqliteParameter("@ID", secilenUrunID) });
                
            // İşlem başarılıysa listeyi yenile
            if (s > 0) { MessageBox.Show("Urun guncellendi."); UrunleriListele(); Temizle(); }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            // Silinecek ürün seçilmiş mi kontrolü
            if (secilenUrunID == 0) { MessageBox.Show("Silinecek urunu secin."); return; }
            
            // Kullanıcıdan silme işlemi için onay alma
            if (MessageBox.Show("Bu urunu silmek istediginize emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Silme sorgusu
                int s = DatabaseHelper.ExecuteNonQuery("DELETE FROM Urunler WHERE UrunID = @ID", new SqliteParameter[] { new SqliteParameter("@ID", secilenUrunID) });
                if (s > 0) { MessageBox.Show("Urun silindi."); UrunleriListele(); Temizle(); }
            }
        }
    }
}
