using System;
using System.Windows.Forms;
using SiparisSistemi.Database;
using SiparisSistemi.Forms;

namespace SiparisSistemi
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana giriş noktası.
        /// Windows Forms uygulamasını başlatan temel metottur.
        /// </summary>
        [STAThread] // COM threading modelinin Single-Threaded Apartment (STA) olmasını sağlar (UI işlemleri için zorunludur)
        static void Main()
        {
            // Windows işletim sisteminin görsel stillerini etkinleştirir
            Application.EnableVisualStyles();
            
            // Metin oluşturma işlemlerinde GDI+ yerine eski GDI kullanımını devre dışı bırakır
            Application.SetCompatibleTextRenderingDefault(false);

            // Uygulama başlamadan önce veritabanını kontrol eder ve yoksa sıfırdan oluşturur
            DatabaseHelper.InitDatabase();

            // Ana masa düzeni formunu (AnaForm) başlatır ve uygulamayı çalıştırır
            Application.Run(new AnaForm());
        }
    }
}
