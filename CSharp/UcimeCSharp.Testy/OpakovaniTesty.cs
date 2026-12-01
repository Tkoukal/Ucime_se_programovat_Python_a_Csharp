using UcimeCSharp.Engine;
using Xunit;

namespace UcimeCSharp.Testy;

/// <summary>Testy logiky opakování (Leitnerovy krabičky) z jádra výukové aplikace.</summary>
public class OpakovaniTesty
{
    [Fact]
    public void NovaOtazka_JeKOpakovani()
    {
        var stav = new StavOtazky();
        Assert.True(stav.JeKopakovani());
    }

    [Fact]
    public void SpravnaOdpoved_PosuneDoVyssiKrabicky_AJeDnesHotova()
    {
        var stav = new StavOtazky();

        stav.Zaznamenej(spravne: true);

        Assert.Equal(1, stav.Krabicka);
        Assert.False(stav.JeKopakovani());   // krabička 1 = zopakovat až zítra
    }

    [Fact]
    public void SpatnaOdpoved_VratiOtazkuDoKrabickyNula()
    {
        var stav = new StavOtazky();
        stav.Zaznamenej(true);
        stav.Zaznamenej(true);

        stav.Zaznamenej(false);

        Assert.Equal(0, stav.Krabicka);
        Assert.Equal(2, stav.Spravne);
        Assert.Equal(1, stav.Spatne);
        Assert.True(stav.JeKopakovani());
    }

    [Fact]
    public void Krabicka_NepretecePresMaximum()
    {
        var stav = new StavOtazky();
        for (int i = 0; i < 20; i++) stav.Zaznamenej(true);
        Assert.Equal(5, stav.Krabicka);
    }
}
