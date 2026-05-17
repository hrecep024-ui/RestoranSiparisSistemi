using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using SiparisSistemi.Database;

namespace SiparisSistemi.Forms
{
    public partial class AnaForm : Form
    {
        private FlowLayoutPanel pnlMasalar = null!;
        private MenuStrip menuStrip1 = null!;
        private StatusStrip statusStrip1 = null!;
        private ToolStripStatusLabel lblDurum = null!;
        private Panel pnlHeader = null!;
        private Label lblBaslik = null!;

        private readonly Color RenkBos = Color.FromArgb(76, 175, 80);
        private readonly Color RenkDolu = Color.FromArgb(244, 67, 54);
        private readonly Color RenkRezerve = Color.FromArgb(255, 193, 7);
        private readonly Color RenkArkaPlan = Color.FromArgb(245, 245, 250);
        private readonly Color RenkHeader = Color.FromArgb(33, 33, 60);

        public AnaForm()
        {
            InitializeComponent();
            MasalariYukle();
        }

        private void InitializeComponent()
        {
            this.Text = "Restoran Siparis ve Masa Yonetim Sistemi";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = RenkArkaPlan;
            this.Font = new Font("Segoe UI", 9);

            pnlHeader = new Panel() { Dock = DockStyle.Top, Height = 60, BackColor = RenkHeader };
            lblBaslik = new Label()
            {
                Text = "RESTORAN SIPARIS VE MASA YONETIM SISTEMI",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblBaslik);

            menuStrip1 = new MenuStrip() { BackColor = Color.FromArgb(48, 48, 80), ForeColor = Color.White, Font = new Font("Segoe UI", 10) };

            var menuUrunler = new ToolStripMenuItem("Urun Yonetimi");
            menuUrunler.Click += (s, e) => { new UrunYonetimForm().ShowDialog(); };
            var menuRezervasyon = new ToolStripMenuItem("Rezervasyonlar");
            menuRezervasyon.Click += (s, e) => { new RezervasyonForm().ShowDialog(); MasalariYukle(); };
            var menuGecmis = new ToolStripMenuItem("Siparis Gecmisi");
            menuGecmis.Click += (s, e) => { new GecmisForm().ShowDialog(); };
            var menuYenile = new ToolStripMenuItem("Yenile");
            menuYenile.Click += (s, e) => MasalariYukle();

            menuStrip1.Items.AddRange(new ToolStripItem[] { menuUrunler, menuRezervasyon, menuGecmis, menuYenile });
            this.MainMenuStrip = menuStrip1;

            statusStrip1 = new StatusStrip() { BackColor = RenkHeader };
            lblDurum = new ToolStripStatusLabel("Hazir") { ForeColor = Color.White };
            statusStrip1.Items.Add(lblDurum);

            pnlMasalar = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill, AutoScroll = true,
                Padding = new Padding(25, 15, 25, 15), BackColor = RenkArkaPlan
            };

            this.Controls.Add(pnlMasalar);
            this.Controls.Add(menuStrip1);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(statusStrip1);
            this.Activated += (s, e) => MasalariYukle();
        }

        private void MasalariYukle()
        {
            // FlowLayoutPanel içindeki mevcut butonları (masaları) temizler
            pnlMasalar.Controls.Clear();
            
            // Veritabanından tüm masaları ID sırasına göre çeker
            DataTable dt = DatabaseHelper.GetData("SELECT MasaID, MasaNo, Durum, Kapasite FROM Masalar ORDER BY MasaID");
            
            // Masaların anlık durum sayılarını tutmak için sayaçlar
            int bosC = 0, doluC = 0, rezC = 0;

            // Her bir masa için döngü
            foreach (DataRow row in dt.Rows)
            {
                // Masa verilerini değişkenlere atama
                int masaId = Convert.ToInt32(row["MasaID"]);
                string masaNo = row["MasaNo"].ToString()!;
                int durum = Convert.ToInt32(row["Durum"]);
                int kapasite = Convert.ToInt32(row["Kapasite"]);
                
                // Durum numarasını (0, 1, 2) okunabilir metne dönüştürme
                string durumT = durum == 0 ? "Bos" : durum == 1 ? "Dolu" : "Rezerve";

                // İlgili durumun sayacını artırma
                if (durum == 0) bosC++; else if (durum == 1) doluC++; else rezC++;

                // Masayı temsil edecek görsel butonu oluşturma
                Button btn = new Button()
                {
                    Text = $"{masaNo}\n{kapasite} Kisi\n[{durumT}]",
                    Width = 140, Height = 120,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.White, Margin = new Padding(10),
                    Tag = masaId, FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand, TextAlign = ContentAlignment.MiddleCenter
                };
                btn.FlatAppearance.BorderSize = 0;

                // Masanın durumuna göre arka plan rengini belirleme
                if (durum == 0) btn.BackColor = RenkBos;
                else if (durum == 1) btn.BackColor = RenkDolu;
                else { btn.BackColor = RenkRezerve; btn.ForeColor = Color.FromArgb(60, 60, 60); }

                // Buton üzerine gelindiğinde (Hover) hafif parlamasını sağlayan görsel efektler
                Color orig = btn.BackColor;
                btn.MouseEnter += (s, e) => ((Button)s!).BackColor = ControlPaint.Light(orig, 0.3f);
                btn.MouseLeave += (s, e) => ((Button)s!).BackColor = orig;
                
                // Tıklanma (Click) olayını bağlama
                btn.Click += BtnMasa_Click;
                
                // Oluşturulan butonu ekrana (panele) ekleme
                pnlMasalar.Controls.Add(btn);
            }
            
            // En alttaki durum çubuğuna güncel sayısal verileri yazdırma
            lblDurum.Text = $"Toplam: {dt.Rows.Count} masa | Bos: {bosC} | Dolu: {doluC} | Rezerve: {rezC}";
        }

        private void BtnMasa_Click(object? sender, EventArgs e)
        {
            // Tıklanan butonu yakalama
            Button b = (Button)sender!;
            
            // Butonun Tag özelliğinde saklanan Masa ID'sini ve Text'inden Masa No'sunu alma
            int masaId = (int)b.Tag;
            string masaNo = b.Text.Split('\n')[0];
            
            // Sipariş detay formunu ilgili masa için (Modal olarak) açma
            new SiparisForm(masaId, masaNo).ShowDialog();
            
            // Sipariş formu kapandığında ana ekrandaki masaların son durumunu yenileme
            MasalariYukle();
        }
    }
}
