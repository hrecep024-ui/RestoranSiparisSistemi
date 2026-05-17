using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;
using System.IO;

namespace SiparisSistemi.Database
{
    /// <summary>
    /// Veritabanı yardımcı sınıfı - ADO.NET ile tüm veritabanı işlemlerini yönetir.
    /// Bu sınıf SQLite kullanır; SQL Server sürümü için CreateDatabase.sql dosyasına bakınız.
    /// </summary>
    public static class DatabaseHelper
    {
        private static readonly string DbFileName = "SiparisSistemi.db";
        private static readonly string ConnectionString = $"Data Source={DbFileName}";

        /// <summary>
        /// Veritabanını başlatır. Yoksa oluşturur ve örnek verileri ekler.
        /// Bu işlem program açılışında bir defa çağrılır.
        /// </summary>
        public static void InitDatabase()
        {
            try
            {
                // Dosyanın diskte olup olmadığını kontrol ediyoruz
                bool isNewDb = !File.Exists(DbFileName);
                using (var conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open(); // Veritabanı bağlantısı açılır
                    if (isNewDb)
                    {
                        // Veritabanı ilk kez açılıyorsa tabloları ve örnek verileri oluştur
                        CreateTables(conn);
                        OrnekVerileriEkle(conn);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı Başlatma Hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tabloları oluşturan SQL komutlarını çalıştırır.
        /// </summary>
        private static void CreateTables(SqliteConnection conn)
        {
            string createTablesSql = @"
                CREATE TABLE IF NOT EXISTS Masalar (
                    MasaID INTEGER PRIMARY KEY AUTOINCREMENT,
                    MasaNo TEXT NOT NULL,
                    Durum INTEGER NOT NULL DEFAULT 0,
                    Kapasite INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Urunler (
                    UrunID INTEGER PRIMARY KEY AUTOINCREMENT,
                    UrunAdi TEXT NOT NULL,
                    Kategori TEXT NOT NULL,
                    Fiyat REAL NOT NULL CHECK (Fiyat >= 0)
                );

                CREATE TABLE IF NOT EXISTS Rezervasyonlar (
                    RezervasyonID INTEGER PRIMARY KEY AUTOINCREMENT,
                    MasaID INTEGER NOT NULL,
                    MusteriAdi TEXT NOT NULL,
                    Telefon TEXT NOT NULL,
                    Tarih DATETIME NOT NULL,
                    FOREIGN KEY (MasaID) REFERENCES Masalar(MasaID)
                );

                CREATE TABLE IF NOT EXISTS Siparisler (
                    SiparisID INTEGER PRIMARY KEY AUTOINCREMENT,
                    MasaID INTEGER NOT NULL,
                    Tarih DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    ToplamTutar REAL NOT NULL DEFAULT 0,
                    HesapOdendiMi INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (MasaID) REFERENCES Masalar(MasaID)
                );

                CREATE TABLE IF NOT EXISTS SiparisDetay (
                    DetayID INTEGER PRIMARY KEY AUTOINCREMENT,
                    SiparisID INTEGER NOT NULL,
                    UrunID INTEGER NOT NULL,
                    Adet INTEGER NOT NULL CHECK (Adet > 0),
                    BirimFiyat REAL NOT NULL,
                    AraToplam REAL NOT NULL,
                    FOREIGN KEY (SiparisID) REFERENCES Siparisler(SiparisID) ON DELETE CASCADE,
                    FOREIGN KEY (UrunID) REFERENCES Urunler(UrunID)
                );
            ";

            using (var cmd = new SqliteCommand(createTablesSql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Veritabanına başlangıç verilerini ekler.
        /// </summary>
        private static void OrnekVerileriEkle(SqliteConnection conn)
        {
            string insertSql = @"
                INSERT INTO Masalar (MasaNo, Durum, Kapasite) VALUES 
                    ('Masa 1', 0, 4), 
                    ('Masa 2', 0, 2), 
                    ('Masa 3', 0, 6), 
                    ('Masa 4', 0, 4), 
                    ('Masa 5', 0, 8),
                    ('Bahçe 1', 0, 4),
                    ('Bahçe 2', 0, 6),
                    ('VIP', 0, 10);

                INSERT INTO Urunler (UrunAdi, Kategori, Fiyat) VALUES 
                    ('Tavuk Döner', 'Yemek', 80.00),
                    ('Adana Kebap', 'Yemek', 150.00),
                    ('Urfa Kebap', 'Yemek', 140.00),
                    ('Lahmacun', 'Yemek', 60.00),
                    ('Pide (Kıymalı)', 'Yemek', 110.00),
                    ('Mercimek Çorbası', 'Yemek', 45.00),
                    ('Karışık Izgara', 'Yemek', 250.00),
                    ('Ayran', 'İçecek', 20.00),
                    ('Kola', 'İçecek', 35.00),
                    ('Çay', 'İçecek', 15.00),
                    ('Türk Kahvesi', 'İçecek', 40.00),
                    ('Su', 'İçecek', 10.00),
                    ('Künefe', 'Tatlı', 90.00),
                    ('Sütlaç', 'Tatlı', 55.00),
                    ('Baklava', 'Tatlı', 120.00);
            ";
            using (var cmd = new SqliteCommand(insertSql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Yeni bir veritabanı bağlantı nesnesi döner.
        /// Using bloğu içinde kullanılarak iş bitince otomatik kapatılır.
        /// </summary>
        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        /// <summary>
        /// INSERT, UPDATE, DELETE gibi veri değiştiren sorguları çalıştırır.
        /// Etkilenen satır sayısını döner.
        /// </summary>
        public static int ExecuteNonQuery(string query, SqliteParameter[]? parameters = null)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqliteCommand(query, conn))
                    {
                        // Eğer parametreler verilmişse SQL Injection'a karşı komuta ekliyoruz
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        return cmd.ExecuteNonQuery(); // Değişikliği veritabanına uygular
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı Hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        /// <summary>
        /// SELECT sorgusu çalıştırır ve sonuçları DataTable olarak döner.
        /// Gelen veriyi DataGridView vb. bileşenlere bağlamak (Binding) için idealdir.
        /// </summary>
        public static DataTable GetData(string query, SqliteParameter[]? parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqliteCommand(query, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        
                        // ExecuteReader, veritabanından satırları okuyan nesnedir
                        using (var reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader); // Okunan veriler DataTable'a yüklenir
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı Okuma Hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt; // Tablo sonucunu döndürür
        }

        /// <summary>
        /// Tek bir değer dönen sorguları çalıştırır (Örn: COUNT, SUM, MAX, last_insert_rowid vb.).
        /// Dönen sonuç obje (object) türündedir, ilgili yere dönüştürülerek kullanılır.
        /// </summary>
        public static object? ExecuteScalar(string query, SqliteParameter[]? parameters = null)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqliteCommand(query, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        
                        // İlk satırın ilk kolonunu döner
                        return cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Değer Okuma Hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}
