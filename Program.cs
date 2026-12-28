using KutuphaneKatalogu.Modeller;
using KutuphaneKatalogu.Hatalar;

try
{
    // 1. Üye ve Kitap oluşturma
    Uye uye1 = new Uye("Ayşe Yılmaz", "05551112233");
    Kitap kitap1 = new Kitap("Suç ve Ceza", 1866, "Dostoyevski", 680);

    Console.WriteLine(uye1);
    Console.WriteLine(kitap1);

    // 2. Ödünç verme işlemi
    kitap1.OduncVer(uye1, DateTime.Today);
    uye1.MateryalEkle(kitap1);
    Dergi dergi1 = new Dergi("Bilim ve Teknik", 2024, 680);
    Dvd dvd1 = new Dvd("Inception", 2010, 148);
Console.WriteLine(dvd1);

Console.WriteLine(dergi1);

    Console.WriteLine("\nÖdünç verildikten sonra:");
    Console.WriteLine(kitap1);
    Console.WriteLine("İade Tarihi: " + kitap1.IadeTarihi?.ToShortDateString());

    // 3. Hatalı giriş testi (Özel Exception kontrolü)
    Kitap hataliKitap = new Kitap("", 2020, "Yazar", 100);
}
catch (GecersizIslemException ex)
{
    Console.WriteLine("\nYakalanan Kural Hatası: " + ex.Message);
}
