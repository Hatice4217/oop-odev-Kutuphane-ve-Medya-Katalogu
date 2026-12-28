using KutuphaneKatalogu.Hatalar;

namespace KutuphaneKatalogu.Modeller;

// Dvd sınıfı, Materyal sınıfından türetilmiş bir alt sınıftır ve DVD'lere özgü özellikleri ve davranışları tanımlar.
public class Dvd : Materyal
{
    private int sureDakika;

    public int SureDakika
    {
        get { return sureDakika; }
        set
        {
            if (value <= 0)
            {
                throw new GecersizIslemException("<süre geçersizse gösterilecek mesaj>");
            }
            sureDakika = value;
        }
    }

    public Dvd(string baslik, int yayinYili, int sureDakika)
        : base(baslik, yayinYili)
    {
        SureDakika = sureDakika;
    }

    // Dvd sınıfı için ödünç süresi sabittir ve 3 gündür.
    public override int OduncSuresiGun()
    {
        return 3;
    }

    public override string ToString()
    {
        return base.ToString() + " | Süre: " + SureDakika + " dk";
    }
}