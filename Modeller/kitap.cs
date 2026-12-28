using KutuphaneKatalogu.Hatalar;

namespace KutuphaneKatalogu.Modeller;

public class Kitap : Materyal
{
    public string Yazar { get; }
    public int SayfaSayisi { get; }

    public Kitap(string baslik, int yayinYili, string yazar, int sayfaSayisi)
        : base(baslik, yayinYili)
    {
        if (string.IsNullOrWhiteSpace(yazar))
            throw new GecersizIslemException("Yazar adı boş olamaz.");
        if (sayfaSayisi <= 0)
            throw new GecersizIslemException("Sayfa sayısı sıfırdan büyük olmalıdır.");

        Yazar = yazar;
        SayfaSayisi = sayfaSayisi;
    }

    public override int OduncSuresiGun()
    {
        return SayfaSayisi > 500 ? 21 : 15;
    }
}
