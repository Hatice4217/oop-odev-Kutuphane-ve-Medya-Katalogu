using System;
using KutuphaneKatalogu.Arayuzler;
using KutuphaneKatalogu.Hatalar;

namespace KutuphaneKatalogu.Modeller;

// Materyal sınıfı, kitap, dergi ve DVD gibi materyallerin ortak özelliklerini ve davranışlarını tanımlar.
public abstract class Materyal : IAranabilir
{
    // Materyal sınıfı için benzersiz bir kimlik numarası oluşturmak için kullanılan sayaç.
    private static int sayac = 0;

    private string baslik = "";
    private int yayinYili;

    public int Id { get; }
    public MateryalDurumu Durum { get; private set; }
    public Uye? OduncAlan { get; private set; }
    public DateTime? OduncTarihi { get; private set; }

    public string Baslik
    {
        get { return baslik; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new GecersizIslemException("Başlık boş olamaz dikkat ediniz.");
            }
            baslik = value;
        }
    }

    public int YayinYili
    {
        get { return yayinYili; }
        set
        {
            if (value <= 0 || value > DateTime.Now.Year)
            {
                throw new GecersizIslemException("Yayın yılı geçersiz ya da gelecekte olarak gözüküyor.");
            }
            yayinYili = value;
        }
    }

    protected Materyal(string baslik, int yayinYili)
    {
        sayac++;
        Id = sayac;
        Baslik = baslik;
        YayinYili = yayinYili;
        Durum = MateryalDurumu.Rafta;
    }

    // Her materyal türü için ödünç süresi farklı olabileceğinden, bu metot soyut olarak tanımlanmıştır ve alt sınıflar tarafından uygulanmalıdır.
    public abstract int OduncSuresiGun();

    public DateTime? IadeTarihi
    {
        get
        {
            if (OduncTarihi == null)
            {
                return null;
            }
            return OduncTarihi.Value.AddDays(OduncSuresiGun());
        }
    }

    public bool GeciktiMi()
    {
        DateTime? iade = IadeTarihi;
        if (Durum != MateryalDurumu.OduncVerildi || iade == null)
        {
            return false;
        }
        return DateTime.Today > iade.Value.Date;
    }

    public int GecikenGun()
    {
        DateTime? iade = IadeTarihi;
        if (!GeciktiMi() || iade == null)
        {
            return 0;
        }
        return (DateTime.Today - iade.Value.Date).Days;
    }

    public decimal GecikmeCezasi()
    {
        return GecikenGun() * 5m;
    }

    // Kutuphane sınıfı kuralları kontrol edip bu metotları çağıracak
    public void OduncVer(Uye uye, DateTime tarih)
    {
        OduncAlan = uye;
        OduncTarihi = tarih;
        Durum = MateryalDurumu.OduncVerildi;
    }

    public void IadeAl()
    {
        OduncAlan = null;
        OduncTarihi = null;
        Durum = MateryalDurumu.Rafta;
    }

    public bool Eslesir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return false;
        }
        return Baslik.Contains(metin, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        return GetType().Name + " #" + Id + " | " + Baslik + " (" + YayinYili + ") | " + Durum;
    }
}