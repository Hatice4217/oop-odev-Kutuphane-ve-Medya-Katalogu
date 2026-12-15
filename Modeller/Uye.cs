using System;
using System.Collections.Generic;
using KutuphaneKatalogu.Arayuzler;
using KutuphaneKatalogu.Hatalar;

namespace KutuphaneKatalogu.Modeller;

// Uye sınıfı, kütüphane üyelerinin bilgilerini ve ödünç aldıkları materyalleri temsil eder.
public class Uye : IAranabilir
{
    private static int sayac = 0;

    private string adSoyad = "";
    private List<Materyal> materyaller = new List<Materyal>();

    public int Id { get; }
    public string Telefon { get; set; }

    public string AdSoyad
    {
        get { return adSoyad; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new GecersizIslemException("<ad boşsa gösterilecek mesaj>");
            }
            adSoyad = value;
        }
    }

    // Üyenin sahip olduğu materyalleri sadece okunabilir şekilde döndürür
    public IReadOnlyList<Materyal> Materyaller
    {
        get { return materyaller; }
    }

    public Uye(string adSoyad, string telefon)
    {
        sayac++;
        Id = sayac;
        AdSoyad = adSoyad;
        Telefon = telefon;
    }

    // Üyenin ödünç aldığı materyalleri eklemek için kullanılan metot
    public void MateryalEkle(Materyal materyal)
    {
        materyaller.Add(materyal);
    }

    public void MateryalCikar(Materyal materyal)
    {
        materyaller.Remove(materyal);
    }

    public bool ElindeGecikmisVarMi()
    {
        foreach (Materyal m in materyaller)
        {
            if (m.GeciktiMi())
            {
                return true;
            }
        }
        return false;
    }

    public bool Eslesir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return false;
        }
        return AdSoyad.Contains(metin, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        return "Üye #" + Id + " | " + AdSoyad + " | " + Telefon + " | Elindeki: " + materyaller.Count;
    }
}