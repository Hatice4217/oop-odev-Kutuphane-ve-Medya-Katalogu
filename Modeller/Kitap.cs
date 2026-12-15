using KutuphaneKatalogu.Hatalar;

namespace KutuphaneKatalogu.Modeller;

// Kitap sınıfı, Materyal sınıfından türetilmiş bir alt sınıftır ve kitaplara özgü özellikleri ve davranışları tanımlar.
public class Kitap : Materyal
{
    private string yazar = "";
    private int sayfaSayisi;

    public string Yazar
    {
        get { return yazar; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new GecersizIslemException("<yazar boşsa gösterilecek mesaj>");
            }
            yazar = value;
        }
    }

    public int SayfaSayisi
    {
        get { return sayfaSayisi; }
        set
        {
            if (value <= 0)
            {
                throw new GecersizIslemException("<sayfa sayısı geçersizse gösterilecek mesaj>");
            }
            sayfaSayisi = value;
        }
    }

    public Kitap(string baslik, int yayinYili, string yazar, int sayfaSayisi)
        : base(baslik, yayinYili)
    {
        Yazar = yazar;
        SayfaSayisi = sayfaSayisi;
    }

    // Kitap sınıfı için ödünç süresi, sayfa sayısına bağlı olarak belirlenir. Eğer kitap 500 sayfadan fazla ise, ödünç süresi 21 gün; aksi takdirde 15 gündür.
    public override int OduncSuresiGun()
    {
        if (SayfaSayisi > 500)
        {
            return 21;
        }
        return 15;
    }

    public override string ToString()
    {
        return base.ToString() + " | Yazar: " + Yazar + " | " + SayfaSayisi + " sayfa";
    }
}