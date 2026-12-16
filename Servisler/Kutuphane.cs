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
      // Verilen Id'ye sahip üyeyi bulur, yoksa hata fırlatır.

    private Uye UyeBul(int uyeId)
    {
        foreach (Uye uye in uyeler)
        {
            if (uye.Id == uyeId)
            {
                return uye;
            }
        }
        throw new GecersizIslemException("Bu Id'ye sahip bir üye bulunamadı.");
    }

    // Verilen Id'ye sahip materyali bulur, yoksa hata fırlatır.
    private Materyal MateryalBul(int materyalId)
    {
        foreach (Materyal materyal in materyaller)
        {
            if (materyal.Id == materyalId)
            {
                return materyal;
            }
        }
        throw new GecersizIslemException("Bu Id'ye sahip bir materyal bulunamadı.");
    }

    // OduncVer metodu, belirli bir materyali belirli bir üyeye ödünç verir. Bu metod, materyalin rafta olup olmadığını, üyenin gecikmiş materyali olup olmadığını ve üyenin aynı anda en fazla 3 materyal alıp almadığını kontrol eder. Eğer tüm kontroller geçerse, materyal ödünç verilir ve üyenin materyal listesine eklenir.
    public void OduncVer(int materyalId, int uyeId, DateTime? tarih = null)
    {
        Materyal materyal = MateryalBul(materyalId);
        Uye uye = UyeBul(uyeId);

        if (materyal.Durum != MateryalDurumu.Rafta)
        {
            throw new GecersizIslemException("Bu materyal rafta değil, ödünç verilemez.");
        }

        if (uye.ElindeGecikmisVarMi())
        {
            throw new GecersizIslemException("Üyenin gecikmiş materyali var, yeni materyal alamaz.");
        }

        if (uye.Materyaller.Count >= 3)
        {
            throw new GecersizIslemException("Bir üye aynı anda en fazla 3 materyal alabilir.");
        }

        DateTime oduncTarihi;
        if (tarih == null)
        {
            oduncTarihi = DateTime.Now;
        }
        else
        {
            oduncTarihi = tarih.Value;
        }

        materyal.OduncVer(uye, oduncTarihi);
        uye.MateryalEkle(materyal);
    }
    
    // IadeAl metodu, ödünçteki bir materyali geri alır ve gecikme cezasını döndürür. Ödünçte olmayan materyal iade alınamaz.
    public decimal IadeAl(int materyalId)
    {
        Materyal materyal = MateryalBul(materyalId);

        if (materyal.Durum != MateryalDurumu.OduncVerildi)
        {
            throw new GecersizIslemException("Bu materyal ödünçte değil, iade alınamaz.");
        }

        // Ceza, iade işleminden ÖNCE hesaplanmalı. İade sonrası ödünç tarihi silinir.
        decimal ceza = materyal.GecikmeCezasi();

        Uye? uye = materyal.OduncAlan;
        if (uye != null)
        {
            uye.MateryalCikar(materyal);
        }

        materyal.IadeAl();
        return ceza;
    }

    // GecikmisleriGetir metodu, gecikmiş materyalleri döndürür. Bu metod, tüm materyalleri kontrol eder ve gecikmiş olanları bir listeye ekler.
    public List<Materyal> GecikmisleriGetir()
    {
        List<Materyal> gecikmisler = new List<Materyal>();

        foreach (Materyal materyal in materyaller)
        {
            if (materyal.GeciktiMi())
            {
                gecikmisler.Add(materyal);
            }
        }

        return gecikmisler;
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