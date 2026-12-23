using System;
using KutuphaneKatalogu.Hatalar;
using KutuphaneKatalogu.Servisler;
using KutuphaneKatalogu.Modeller;

namespace KutuphaneKatalogu;

// Program.cs dosyası, kütüphane ve medya kataloğu uygulamasının ana giriş noktasıdır. Bu dosya, kullanıcıdan giriş alır ve çeşitli işlemleri yönetir. Kullanıcı menüsünden seçim yapabilir ve seçilen işleme göre ilgili metotlar çağrılır. Hatalar, GecersizIslemException sınıfı ile yakalanır ve kullanıcıya uygun mesajlar gösterilir.
public class Program
{
    private static Kutuphane kutuphane = new Kutuphane();

    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        OrnekVerileriYukle();   
        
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

        // Örnek verileri yükleyen metot. Bu metot, uygulama başlatıldığında bazı üyeler ve materyaller ekler, böylece kullanıcı uygulamayı test edebilir.
    private static void OrnekVerileriYukle()
    {
        Uye ayse = new Uye("Ayşe Yılmaz", "0532 111 22 33");
        Uye mehmet = new Uye("Mehmet Demir", "0533 444 55 66");
        Uye zeynep = new Uye("Zeynep Kaya", "0534 777 88 99");

        kutuphane.UyeEkle(ayse);
        kutuphane.UyeEkle(mehmet);
        kutuphane.UyeEkle(zeynep);

        Kitap sefiller = new Kitap("Sefiller", 1862, "Victor Hugo", 1463);
        Kitap kucukPrens = new Kitap("Küçük Prens", 1943, "Antoine de Saint-Exupéry", 96);
        Kitap sucVeCeza = new Kitap("Suç ve Ceza", 1866, "Fyodor Dostoyevski", 671);
        Dergi bilimTeknik = new Dergi("Bilim ve Teknik", 2024, 650);
        Dergi nationalGeographic = new Dergi("National Geographic", 2023, 12);
        Dvd inception = new Dvd("Inception", 2010, 148);

        kutuphane.MateryalEkle(sefiller);
        kutuphane.MateryalEkle(kucukPrens);
        kutuphane.MateryalEkle(sucVeCeza);
        kutuphane.MateryalEkle(bilimTeknik);
        kutuphane.MateryalEkle(nationalGeographic);
        kutuphane.MateryalEkle(inception);

        // Örnek ödünç verme işlemleri
        kutuphane.OduncVer(kucukPrens.Id, ayse.Id, DateTime.Now.AddDays(-20));
        kutuphane.OduncVer(bilimTeknik.Id, mehmet.Id, DateTime.Now.AddDays(-10));
        kutuphane.OduncVer(inception.Id, zeynep.Id, DateTime.Now.AddDays(-1));
        kutuphane.OduncVer(sefiller.Id, zeynep.Id, DateTime.Now.AddDays(-5));
    }

    // Kullanıcıdan sayı girişi almak için kullanılan metot. Kullanıcı geçerli bir sayı girene kadar tekrar tekrar giriş ister.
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
        string adSoyad = MetinOku("Ad soyad: ");
        string telefon = MetinOku("Telefon: ");

        Uye uye = new Uye(adSoyad, telefon);
        kutuphane.UyeEkle(uye);

        Console.WriteLine("Üye eklendi: " + uye);
    }

    private static void KayitEkle()
    {
        Console.WriteLine("1. Kitap");
        Console.WriteLine("2. Dergi");
        Console.WriteLine("3. DVD");
        int tur = SayiOku("Tür seçin: ");

        if (tur < 1 || tur > 3)
        {
            throw new GecersizIslemException("Geçersiz tür seçimi.");
        }

        string baslik = MetinOku("Başlık: ");
        int yayinYili = SayiOku("Yayın yılı: ");

        Materyal materyal;
        if (tur == 1)
        {
            string yazar = MetinOku("Yazar: ");
            int sayfaSayisi = SayiOku("Sayfa sayısı: ");
            materyal = new Kitap(baslik, yayinYili, yazar, sayfaSayisi);
        }
        else if (tur == 2)
        {
            int sayiNo = SayiOku("Sayı no: ");
            materyal = new Dergi(baslik, yayinYili, sayiNo);
        }
        else
        {
            int sureDakika = SayiOku("Süre (dakika): ");
            materyal = new Dvd(baslik, yayinYili, sureDakika);
        }

        kutuphane.MateryalEkle(materyal);
        Console.WriteLine("Kayıt eklendi: " + materyal);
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