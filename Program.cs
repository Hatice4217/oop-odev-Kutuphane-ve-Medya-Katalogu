using System;
using KutuphaneKatalogu.Hatalar;
using KutuphaneKatalogu.Servisler;

namespace KutuphaneKatalogu;

// Program.cs dosyası, kütüphane ve medya kataloğu uygulamasının ana giriş noktasıdır. Bu dosya, kullanıcıdan giriş alır ve çeşitli işlemleri yönetir. Kullanıcı menüsünden seçim yapabilir ve seçilen işleme göre ilgili metotlar çağrılır. Hatalar, GecersizIslemException sınıfı ile yakalanır ve kullanıcıya uygun mesajlar gösterilir.
public class Program
{
    private static Kutuphane kutuphane = new Kutuphane();

    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool devam = true;
        while (devam)
        {
            MenuYazdir();
            int secim = SayiOku("Seçiminiz: ");

            try
            {
                switch (secim)
                {
                    case 1:
                        UyeEkle();
                        break;
                    case 2:
                        KayitEkle();
                        break;
                    case 3:
                        TumunuListele();
                        break;
                    case 4:
                        Ara();
                        break;
                    case 5:
                        OduncVer();
                        break;
                    case 6:
                        IadeAl();
                        break;
                    case 7:
                        Rapor();
                        break;
                    case 0:
                        devam = false;
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim, lütfen menüdeki numaralardan birini girin.");
                        break;
                }
            }
            catch (GecersizIslemException hata)
            {
                Console.WriteLine("Hata: " + hata.Message);
            }
        }
    }

    private static void MenuYazdir()
    {
        Console.WriteLine();
        Console.WriteLine("=== Kütüphane ve Medya Kataloğu ===");
        Console.WriteLine("1. Üye ekle");
        Console.WriteLine("2. Kayıt ekle (Kitap / Dergi / DVD)");
        Console.WriteLine("3. Tümünü listele");
        Console.WriteLine("4. Ara");
        Console.WriteLine("5. Ödünç ver");
        Console.WriteLine("6. İade al");
        Console.WriteLine("7. Rapor");
        Console.WriteLine("0. Çıkış");
    }

    // Kullanıcı sayı girene kadar tekrar sorar, böylece harf girince program çökmez.
    private static int SayiOku(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            string? giris = Console.ReadLine();
            int sayi;
            if (int.TryParse(giris, out sayi))
            {
                return sayi;
            }
            Console.WriteLine("Lütfen geçerli bir sayı girin.");
        }
    }

    private static string MetinOku(string mesaj)
    {
        Console.Write(mesaj);
        string? giris = Console.ReadLine();
        if (giris == null)
        {
            return "";
        }
        return giris;
    }

    // Aşağıdaki metotları sırayla dolduracağız.
    private static void UyeEkle()
    {
        Console.WriteLine("Üye ekleme henüz yazılmadı.");
    }

    private static void KayitEkle()
    {
        Console.WriteLine("Kayıt ekleme henüz yazılmadı.");
    }

    private static void TumunuListele()
    {
        Console.WriteLine("Listeleme henüz yazılmadı.");
    }

    private static void Ara()
    {
        Console.WriteLine("Arama henüz yazılmadı.");
    }

    private static void OduncVer()
    {
        Console.WriteLine("Ödünç verme henüz yazılmadı.");
    }

    private static void IadeAl()
    {
        Console.WriteLine("İade alma henüz yazılmadı.");
    }

    private static void Rapor()
    {
        Console.WriteLine("Rapor henüz yazılmadı.");
    }
}