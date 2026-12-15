using System;
using System.Collections.Generic;
using KutuphaneKatalogu.Arayuzler;
using KutuphaneKatalogu.Hatalar;
using KutuphaneKatalogu.Modeller;

namespace KutuphaneKatalogu.Servisler;

// Kutuphane sınıfı, kütüphane üyelerini ve materyalleri yönetmek için kullanılan bir servis sınıfıdır. Bu sınıf, üyeleri ve materyalleri ekleme, arama ve listeleme gibi işlemleri sağlar.
public class Kutuphane
{
    private List<Uye> uyeler = new List<Uye>();
    private List<Materyal> materyaller = new List<Materyal>();

    public IReadOnlyList<Uye> Uyeler
    {
        get { return uyeler; }
    }

    public IReadOnlyList<Materyal> Materyaller
    {
        get { return materyaller; }
    }

    public void UyeEkle(Uye uye)
    {
        uyeler.Add(uye);
    }

    public void MateryalEkle(Materyal materyal)
    {
        materyaller.Add(materyal);
    }

    // Ara metodu, verilen metinle eşleşen üyeleri ve materyalleri arar ve sonuçları bir liste olarak döndürür. Bu metot, IAranabilir arayüzünü uygulayan tüm nesneleri aramak için kullanılabilir.
    public List<IAranabilir> Ara(string metin)
    {
        List<IAranabilir> sonuc = new List<IAranabilir>();

        foreach (Uye uye in uyeler)
        {
            if (uye.Eslesir(metin))
            {
                sonuc.Add(uye);
            }
        }

        foreach (Materyal materyal in materyaller)
        {
            if (materyal.Eslesir(metin))
            {
                sonuc.Add(materyal);
            }
        }

        return sonuc;
    }
}