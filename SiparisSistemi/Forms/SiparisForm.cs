using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using SiparisSistemi.Database;

namespace SiparisSistemi.Forms
{
    public partial class SiparisForm : Form
    {
        private int masaId;
        private string masaNo;
        private int aktifSiparisId = 0;

        private ComboBox cmbUrunler = null!;
        private NumericUpDown numAdet = null!;
        private Button btnEkle = null!, btnSil = null!, btnHesapKapat = null!, btnMasaTasi = null!;
        private DataGridView dgvSiparisDetay = null!;
        private Label lblToplam = null!, lblMasaNo = null!;
        private ComboBox cmbHedefMasa = null!;

        public SiparisForm(int masaId, string masaNo)
        {
            this.masaId = masaId;
            this.masaNo = masaNo;
            InitializeComponent();
            UrunleriYukle();
            HedefMasalariYukle();
            AktifSiparisiBul();
        }

        private void InitializeComponent()
        {
            this.Text = $"{masaNo} - Siparis Detayi";
            this.Size = new Size(850, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 250);
            this.Font = new Font("Segoe UI", 9);

            lblMasaNo = new Label() { Text = $"Secili Masa: {masaNo}", Location = new Point(20, 15), AutoSize = true, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(33, 33, 60) };

            Label lblUrun = new Label() { Text = "Urun:", Location = new Point(20, 55), AutoSize = true };
            cmbUrunler = new ComboBox() { Location = new Point(70, 52), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblAdet = new Label() { Text = "Adet:", Location = new Point(260, 55), AutoSize = true };
            numAdet = new NumericUpDown() { Location = new Point(305, 52), Width = 60, Minimum = 1, Value = 1 };

            btnEkle = new Button() { Text = "Ekle", Location = new Point(380, 50), Width = 80, Height = 28, BackColor = Color.FromArgb(76, 175, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.Click += BtnEkle_Click;

            btnSil = new Button() { Text = "Secili Sil", Location = new Point(470, 50), Width = 90, Height = 28, BackColor = Color.FromArgb(244, 67, 54), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;

            dgvSiparisDetay = new DataGridView()
            {
                Location = new Point(20, 90), Size = new Size(540, 350),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };

            lblToplam = new Label() { Text = "Toplam: 0.00 TL", Location = new Point(20, 455), AutoSize = true, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(244, 67, 54) };

            // Sag panel
            btnHesapKapat = new Button() { Text = "Hesabi Kapat", Location = new Point(600, 90), Width = 200, Height = 50, BackColor = Color.FromArgb(244, 67, 54), ForeColor = Color.White, Font = new Font("Segoe UI", 11, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnHesapKapat.FlatAppearance.BorderSize = 0;
            btnHesapKapat.Click += BtnHesapKapat_Click;

            Label lblTasi = new Label() { Text = "Masa Tasi (Hedef):", Location = new Point(600, 170), AutoSize = true };
            cmbHedefMasa = new ComboBox() { Location = new Point(600, 195), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            btnMasaTasi = new Button() { Text = "Masayi Tasi", Location = new Point(600, 230), Width = 200, Height = 40, BackColor = Color.FromArgb(33, 150, 243), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnMasaTasi.FlatAppearance.BorderSize = 0;
            btnMasaTasi.Click += BtnMasaTasi_Click;

            this.Controls.AddRange(new Control[] { lblMasaNo, lblUrun, cmbUrunler, lblAdet, numAdet, btnEkle, btnSil, dgvSiparisDetay, lblToplam, btnHesapKapat, lblTasi, cmbHedefMasa, btnMasaTasi });
        }

        private void UrunleriYukle()
        {
            DataTable dt = DatabaseHelper.GetData("SELECT UrunID, UrunAdi || ' - ' || printf('%.2f', Fiyat) || ' TL' AS Gosterim, UrunID FROM Urunler ORDER BY Kategori, UrunAdi");
            DataTable urunDt = DatabaseHelper.GetData("SELECT UrunID, UrunAdi FROM Urunler ORDER BY Kategori, UrunAdi");
            cmbUrunler.DataSource = urunDt;
            cmbUrunler.DisplayMember = "UrunAdi";
            cmbUrunler.ValueMember = "UrunID";
        }

        private void HedefMasalariYukle()
        {
            DataTable dt = DatabaseHelper.GetData("SELECT MasaID, MasaNo FROM Masalar WHERE Durum = 0 AND MasaID != @MasaID",
                new SqliteParameter[] { new SqliteParameter("@MasaID", masaId) });
            cmbHedefMasa.DataSource = dt;
            cmbHedefMasa.DisplayMember = "MasaNo";
            cmbHedefMasa.ValueMember = "MasaID";
        }

        private void AktifSiparisiBul()
        {
            DataTable dt = DatabaseHelper.GetData("SELECT SiparisID, ToplamTutar FROM Siparisler WHERE MasaID = @MasaID AND HesapOdendiMi = 0",
                new SqliteParameter[] { new SqliteParameter("@MasaID", masaId) });

            if (dt.Rows.Count > 0)
            {
                aktifSiparisId = Convert.ToInt32(dt.Rows[0]["SiparisID"]);
                decimal toplam = Convert.ToDecimal(dt.Rows[0]["ToplamTutar"]);
                lblToplam.Text = $"Toplam: {toplam:N2} TL";
                SiparisDetayYukle();
            }
            else
            {
                aktifSiparisId = 0;
                lblToplam.Text = "Toplam: 0.00 TL";
                dgvSiparisDetay.DataSource = null;
            }
        }

        private void SiparisDetayYukle()
        {
            if (aktifSiparisId > 0)
            {
                string q = @"SELECT sd.DetayID, u.UrunAdi, sd.BirimFiyat, sd.Adet, sd.AraToplam 
                    FROM SiparisDetay sd INNER JOIN Urunler u ON sd.UrunID = u.UrunID 
                    WHERE sd.SiparisID = @SID";
                dgvSiparisDetay.DataSource = DatabaseHelper.GetData(q, new SqliteParameter[] { new SqliteParameter("@SID", aktifSiparisId) });
                if (dgvSiparisDetay.Columns["DetayID"] != null)
                    dgvSiparisDetay.Columns["DetayID"].Visible = false;
            }
        }

        private void ToplamTutarGuncelle()
        {
            if (aktifSiparisId > 0)
            {
                // Mevcut siparişe ait tüm ürünlerin ara toplamlarını (Fiyat * Adet) toplar
                object? sonuc = DatabaseHelper.ExecuteScalar("SELECT SUM(AraToplam) FROM SiparisDetay WHERE SiparisID = @SID",
                    new SqliteParameter[] { new SqliteParameter("@SID", aktifSiparisId) });
                decimal yeniToplam = (sonuc != null && sonuc != DBNull.Value) ? Convert.ToDecimal(sonuc) : 0;

                // Hesaplanan yeni toplamı Siparişler tablosundaki ToplamTutar alanına yazar
                DatabaseHelper.ExecuteNonQuery("UPDATE Siparisler SET ToplamTutar = @Toplam WHERE SiparisID = @SID",
                    new SqliteParameter[] { new SqliteParameter("@Toplam", yeniToplam), new SqliteParameter("@SID", aktifSiparisId) });

                // Ekrandaki toplam tutar etiketini günceller
                lblToplam.Text = $"Toplam: {yeniToplam:N2} TL";
            }
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            // Ürün seçili değilse işlem yapma
            if (cmbUrunler.SelectedValue == null) return;
            int urunId = Convert.ToInt32(cmbUrunler.SelectedValue);
            int adet = (int)numAdet.Value;

            // Veritabanından seçilen ürünün anlık fiyatını çek
            object? fiyatObj = DatabaseHelper.ExecuteScalar("SELECT Fiyat FROM Urunler WHERE UrunID = @UID", new SqliteParameter[] { new SqliteParameter("@UID", urunId) });
            if (fiyatObj == null) return;
            decimal fiyat = Convert.ToDecimal(fiyatObj);
            decimal araToplam = fiyat * adet;

            // Masada daha önceden açık sipariş yoksa yeni bir sipariş kaydı oluştur
            if (aktifSiparisId == 0)
            {
                // Yeni siparişi ekler ve oluşan ID'yi (last_insert_rowid) döndürür
                object? result = DatabaseHelper.ExecuteScalar("INSERT INTO Siparisler (MasaID, Tarih, ToplamTutar, HesapOdendiMi) VALUES (@MID, CURRENT_TIMESTAMP, 0, 0); SELECT last_insert_rowid();",
                    new SqliteParameter[] { new SqliteParameter("@MID", masaId) });
                aktifSiparisId = Convert.ToInt32(result);
                
                // Sipariş açıldığı için masanın durumunu "Dolu" (1) olarak güncelle
                DatabaseHelper.ExecuteNonQuery("UPDATE Masalar SET Durum = 1 WHERE MasaID = @MID", new SqliteParameter[] { new SqliteParameter("@MID", masaId) });
            }

            // Seçilen ürün daha önceden bu siparişe eklenmiş mi kontrol et
            object? mevcutDetay = DatabaseHelper.ExecuteScalar("SELECT DetayID FROM SiparisDetay WHERE SiparisID = @SID AND UrunID = @UID",
                new SqliteParameter[] { new SqliteParameter("@SID", aktifSiparisId), new SqliteParameter("@UID", urunId) });

            if (mevcutDetay != null && mevcutDetay != DBNull.Value)
            {
                // Ürün zaten varsa sadece adedini ve ara toplamını artır
                DatabaseHelper.ExecuteNonQuery("UPDATE SiparisDetay SET Adet = Adet + @Adet, AraToplam = AraToplam + @AT WHERE DetayID = @DID",
                    new SqliteParameter[] { new SqliteParameter("@Adet", adet), new SqliteParameter("@AT", araToplam), new SqliteParameter("@DID", mevcutDetay) });
            }
            else
            {
                // Ürün ilk defa ekleniyorsa yeni detay satırı oluştur
                DatabaseHelper.ExecuteNonQuery("INSERT INTO SiparisDetay (SiparisID, UrunID, Adet, BirimFiyat, AraToplam) VALUES (@SID, @UID, @Adet, @BF, @AT)",
                    new SqliteParameter[] { new SqliteParameter("@SID", aktifSiparisId), new SqliteParameter("@UID", urunId), new SqliteParameter("@Adet", adet), new SqliteParameter("@BF", fiyat), new SqliteParameter("@AT", araToplam) });
            }

            // Toplam tutarı yeniden hesapla ve listeyi yenile
            ToplamTutarGuncelle();
            SiparisDetayYukle();
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            // Silinecek sipariş satırı (ürün) seçilmiş mi kontrolü
            if (dgvSiparisDetay.SelectedRows.Count == 0) { MessageBox.Show("Lutfen silinecek urunu secin."); return; }
            int detayId = Convert.ToInt32(dgvSiparisDetay.SelectedRows[0].Cells["DetayID"].Value);

            if (MessageBox.Show("Bu urunu siparisten cikar?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Ürünü siparişten (SiparisDetay tablosundan) sil
                DatabaseHelper.ExecuteNonQuery("DELETE FROM SiparisDetay WHERE DetayID = @DID", new SqliteParameter[] { new SqliteParameter("@DID", detayId) });
                
                // Kalan ürünler üzerinden toplam tutarı yeniden hesapla
                ToplamTutarGuncelle();
                SiparisDetayYukle();

                // Eğer siparişteki son ürün de silindiyse, artık boş olan sipariş kaydını tamamen sil ve masayı boşalt
                object? kalan = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM SiparisDetay WHERE SiparisID = @SID", new SqliteParameter[] { new SqliteParameter("@SID", aktifSiparisId) });
                if (Convert.ToInt32(kalan) == 0)
                {
                    DatabaseHelper.ExecuteNonQuery("DELETE FROM Siparisler WHERE SiparisID = @SID", new SqliteParameter[] { new SqliteParameter("@SID", aktifSiparisId) });
                    DatabaseHelper.ExecuteNonQuery("UPDATE Masalar SET Durum = 0 WHERE MasaID = @MID", new SqliteParameter[] { new SqliteParameter("@MID", masaId) });
                    aktifSiparisId = 0;
                    lblToplam.Text = "Toplam: 0.00 TL";
                    dgvSiparisDetay.DataSource = null; // Listeyi temizle
                }
            }
        }

        private void BtnHesapKapat_Click(object? sender, EventArgs e)
        {
            // Eğer sipariş yoksa hesabı kapatma butonunun çalışmasını engelle
            if (aktifSiparisId == 0) { MessageBox.Show("Acik siparis bulunmamaktadir."); return; }
            
            // Onay al
            if (MessageBox.Show("Hesabi kapatmak istiyor musunuz?", "Hesap Kapat", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Siparişi geçmişe kaydet (HesapOdendiMi = 1)
                DatabaseHelper.ExecuteNonQuery("UPDATE Siparisler SET HesapOdendiMi = 1 WHERE SiparisID = @SID", new SqliteParameter[] { new SqliteParameter("@SID", aktifSiparisId) });
                
                // Masayı boş durumuna al
                DatabaseHelper.ExecuteNonQuery("UPDATE Masalar SET Durum = 0 WHERE MasaID = @MID", new SqliteParameter[] { new SqliteParameter("@MID", masaId) });
                MessageBox.Show("Hesap kapatildi. Masa artik bos.");
                this.Close(); // Formu kapat, ana ekrana dön
            }
        }

        private void BtnMasaTasi_Click(object? sender, EventArgs e)
        {
            if (aktifSiparisId == 0) { MessageBox.Show("Tasinacak siparis yok."); return; }
            if (cmbHedefMasa.SelectedValue == null) { MessageBox.Show("Hedef masa secin."); return; }
            int hedefId = Convert.ToInt32(cmbHedefMasa.SelectedValue);

            if (MessageBox.Show("Siparisi secili masaya tasi?", "Masa Tasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Açık siparişin masa ID'sini hedef masanın ID'si ile değiştirir
                DatabaseHelper.ExecuteNonQuery("UPDATE Siparisler SET MasaID = @HID WHERE SiparisID = @SID", new SqliteParameter[] { new SqliteParameter("@HID", hedefId), new SqliteParameter("@SID", aktifSiparisId) });
                
                // Eski masayı Boş (0) yapar
                DatabaseHelper.ExecuteNonQuery("UPDATE Masalar SET Durum = 0 WHERE MasaID = @MID", new SqliteParameter[] { new SqliteParameter("@MID", masaId) });
                
                // Yeni (hedef) masayı Dolu (1) yapar
                DatabaseHelper.ExecuteNonQuery("UPDATE Masalar SET Durum = 1 WHERE MasaID = @HID", new SqliteParameter[] { new SqliteParameter("@HID", hedefId) });
                
                MessageBox.Show("Masa tasima basarili.");
                this.Close(); // İşlem bittikten sonra sipariş penceresini kapatır
            }
        }
    }
}
