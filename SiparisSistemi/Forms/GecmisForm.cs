using System;
using System.Drawing;
using System.Windows.Forms;
using SiparisSistemi.Database;

namespace SiparisSistemi.Forms
{
    public partial class GecmisForm : Form
    {
        private DataGridView dgvGecmis = null!;
        private Label lblGunlukKazanc = null!;

        public GecmisForm()
        {
            InitializeComponent();
            GecmisiListele();
            KazanciHesapla();
        }

        private void InitializeComponent()
        {
            this.Text = "Siparis ve Kasa Gecmisi";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 250);
            this.Font = new Font("Segoe UI", 9);

            dgvGecmis = new DataGridView()
            {
                Location = new Point(20, 20), Size = new Size(740, 380),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };

            lblGunlukKazanc = new Label() 
            { 
                Text = "Bugunku Kazanc: 0.00 TL", 
                Location = new Point(20, 420), AutoSize = true, 
                Font = new Font("Segoe UI", 13, FontStyle.Bold), 
                ForeColor = Color.FromArgb(76, 175, 80)
            };

            this.Controls.Add(dgvGecmis);
            this.Controls.Add(lblGunlukKazanc);
        }

        private void GecmisiListele()
        {
            // HesapOdendiMi = 1 olan (kapatılmış) siparişleri getiren SQL sorgusu
            // Masalar ve Siparisler tabloları birleştirilerek (INNER JOIN) masa adı da alınır
            // Sonuçlar tarihe göre azalan (en yeni en üstte) şekilde sıralanır
            string query = @"
                SELECT s.SiparisID, m.MasaNo, s.Tarih, s.ToplamTutar 
                FROM Siparisler s
                INNER JOIN Masalar m ON s.MasaID = m.MasaID
                WHERE s.HesapOdendiMi = 1
                ORDER BY s.Tarih DESC";
                
            // Sorgu çalıştırılır ve dönen DataTable gridview'a veri kaynağı olarak atanır
            dgvGecmis.DataSource = DatabaseHelper.GetData(query);
            
            // SiparisID kolonu arka planda kullanıldığı için kullanıcıdan gizlenir
            if (dgvGecmis.Columns["SiparisID"] != null) dgvGecmis.Columns["SiparisID"].Visible = false;
        }

        private void KazanciHesapla()
        {
            // Sadece bugün (date('now')) kapatılmış (HesapOdendiMi = 1) siparişlerin toplam tutarını hesaplar
            string query = @"
                SELECT SUM(ToplamTutar) 
                FROM Siparisler 
                WHERE HesapOdendiMi = 1 
                AND date(Tarih) = date('now')";
                
            // Tek bir sonuç (SUM) döneceği için ExecuteScalar metodu kullanılır
            object? sonuc = DatabaseHelper.ExecuteScalar(query);
            
            // Eğer sonuç boş dönmezse (NULL veya DBNull değilse) kazanç etiketine yazdırılır
            if (sonuc != null && sonuc != DBNull.Value)
            {
                lblGunlukKazanc.Text = $"Bugunku Kazanc: {Convert.ToDecimal(sonuc):N2} TL";
            }
        }
    }
}
