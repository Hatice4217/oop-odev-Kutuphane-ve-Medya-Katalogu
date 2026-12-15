using KutuphaneKatalogu.Hatalar;

namespace KutuphaneKatalogu.Modeller;

// Dergi sınıfı, Materyal sınıfından türetilmiş bir alt sınıftır ve dergilere özgü özellikleri ve davranışları tanımlar.
public class Dergi : Materyal
{
    private int sayiNo;

    public int SayiNo
    {
        get { return sayiNo; }
        set
        {
            if (value <= 0)
            {
                throw new GecersizIslemException("<sayı no geçersizse gösterilecek mesaj>");
            }
            sayiNo = value;
        }
    }

    public Dergi(string baslik, int yayinYili, int sayiNo)
        : base(baslik, yayinYili)
    {
        SayiNo = sayiNo;
    }

    // Dergi sınıfı için ödünç süresi sabittir ve 7 gündür.
    public override int OduncSuresiGun()
    {
        return 7;
    }

    public override string ToString()
    {
        return base.ToString() + " | Sayı: " + SayiNo;
    }
}