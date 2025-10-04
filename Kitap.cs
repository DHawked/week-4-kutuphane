using System;

namespace PatikaKutuphane
{
    // Class: Nesne yönelimli programlamada veri ve davranışları bir arada tutan yapıdır
    // Kitap sınıfı, kitap nesnelerinin özelliklerini ve davranışlarını tanımlar
    public class Kitap
    {
        // Property: Sınıfın özelliklerini tanımlayan yapılardır
        // Bu özellikler kitap nesnesinin sahip olacağı bilgileri tutar
        public string Ad { get; set; }
        public string YazarAdi { get; set; }
        public string YazarSoyadi { get; set; }
        public int SayfaSayisi { get; set; }
        public string Yayinevi { get; set; }
        public DateTime KayitTarihi { get; set; }

        // Constructor: Nesne oluşturulurken çalışan özel metotlardır
        // Default Constructor: Parametre almadan çalışan constructor
        // Bu constructor ile boş bir kitap nesnesi oluşturulabilir
        public Kitap()
        {
            // KayıtTarihi otomatik olarak o anki tarih ve saat olarak atanır
            KayitTarihi = DateTime.Now;
        }

        // Parametreli Constructor: Belirli parametreleri alarak çalışan constructor
        // Bu constructor ile kitap bilgileri nesne oluşturulurken atanabilir
        public Kitap(string ad, string yazarAdi, int sayfaSayisi, string yayinevi)
        {
            Ad = ad;
            YazarAdi = yazarAdi;
            SayfaSayisi = sayfaSayisi;
            Yayinevi = yayinevi;
            // KayıtTarihi otomatik olarak o anki tarih ve saat olarak atanır
            KayitTarihi = DateTime.Now;
        }

        // Kitap bilgilerini ekrana yazdıran metot
        public void KitapBilgileriniYazdir()
        {
            Console.WriteLine("=== Kitap Bilgileri ===");
            Console.WriteLine($"Kitap Adı: {Ad}");
            Console.WriteLine($"Yazar: {YazarAdi} {YazarSoyadi}");
            Console.WriteLine($"Sayfa Sayısı: {SayfaSayisi}");
            Console.WriteLine($"Yayınevi: {Yayinevi}");
            Console.WriteLine($"Kayıt Tarihi: {KayitTarihi:dd.MM.yyyy HH:mm}");
            Console.WriteLine("=======================");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // New: Bellekte yeni bir nesne oluşturmak için kullanılan anahtar kelime
            // Default constructor kullanarak boş bir kitap nesnesi oluşturuluyor
            Kitap kitap1 = new Kitap();
            
            // Oluşturulan nesnenin özelliklerine değer atanıyor
            kitap1.Ad = "Adı Aylin";
            kitap1.YazarAdi = "Ayşe";
            kitap1.YazarSoyadi = "Kulin";
            kitap1.SayfaSayisi = 398;
            kitap1.Yayinevi = "Remzi Kitabevi";

            Console.WriteLine("Default Constructor ile oluşturulan kitap:");
            kitap1.KitapBilgileriniYazdir();

            Console.WriteLine();

            // Parametreli constructor kullanarak kitap nesnesi oluşturuluyor
            // Bu durumda kitap bilgileri nesne oluşturulurken parametre olarak veriliyor
            Kitap kitap2 = new Kitap("Adı Aylin", "Ayşe", 398, "Remzi Kitabevi");
            kitap2.YazarSoyadi = "Kulin"; // YazarSoyadi parametreli constructor'da yok, sonradan atanıyor

            Console.WriteLine("Parametreli Constructor ile oluşturulan kitap:");
            kitap2.KitapBilgileriniYazdir();

            Console.WriteLine("\nÇıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
