namespace KutuphaneKatalogu.Arayuzler;


public interface IAranabilir
{  
    // Verilen metin bu nesneyle eşleşiyorsa true, eşleşmiyorsa false döner

    bool Eslesir(string metin);
}