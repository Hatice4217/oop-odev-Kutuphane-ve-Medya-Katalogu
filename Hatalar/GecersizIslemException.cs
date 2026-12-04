using System;

namespace KutuphaneKatalogu.Hatalar;

// GecersizIslemException, kütüphane katalogunda geçersiz bir işlemi temsil eder.
public class GecersizIslemException : Exception
{
    public GecersizIslemException(string mesaj) : base(mesaj)
    {
    }
}