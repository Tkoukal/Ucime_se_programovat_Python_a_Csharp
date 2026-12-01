using Xunit;

namespace UcimeCSharp.Testy;

/// <summary>
/// TVOJE TESTY (cvičení k lekci 18). Odstraň Skip a doplň testy.
/// Testuj vzorová řešení z UcimeCSharp.Reseni (nebo své vlastní třídy).
/// </summary>
public class MojeTesty
{
    [Fact(Skip = "Cvičení: napiš test, že Cv03.JePrvocislo(97) je true a (91) false")]
    public void JePrvocislo_RozpoznaPrvocisla()
    {
        // Assert.True(UcimeCSharp.Reseni.Cv03.JePrvocislo(97));
    }

    [Fact(Skip = "Cvičení: ověř, že Ucet.Vyber vyhodí InvalidOperationException při nedostatku peněz (Assert.Throws)")]
    public void Ucet_VyberVicNezZustatek_VyhodiVyjimku()
    {
        // var ucet = new UcimeCSharp.Reseni.Cv09.Ucet("Eva");
        // Assert.Throws<InvalidOperationException>(() => ucet.Vyber(10));
    }
}
