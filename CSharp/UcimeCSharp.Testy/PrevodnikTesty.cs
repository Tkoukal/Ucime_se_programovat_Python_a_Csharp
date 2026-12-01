using UcimeCSharp.Projekty;
using Xunit;

namespace UcimeCSharp.Testy;

/// <summary>
/// Ukázka unit testů. Každý test má tři části – AAA:
///   Arrange (připrav), Act (proveď), Assert (ověř).
/// </summary>
public class PrevodnikTesty
{
    [Fact]   // [Fact] = jeden test bez parametrů
    public void CelsiusNaFahrenheit_BodVaruVody_Vrati212()
    {
        // Arrange
        double celsius = 100;

        // Act
        double vysledek = P03_Prevodnik.CelsiusNaFahrenheit(celsius);

        // Assert
        Assert.Equal(212, vysledek, precision: 6);
    }

    [Theory]  // [Theory] = stejný test pro víc vstupů
    [InlineData(0, 32)]
    [InlineData(-40, -40)]
    [InlineData(37, 98.6)]
    public void CelsiusNaFahrenheit_ZnameHodnoty(double c, double ocekavane)
    {
        Assert.Equal(ocekavane, P03_Prevodnik.CelsiusNaFahrenheit(c), precision: 6);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(42.195)]
    [InlineData(0)]
    public void KmNaMile_APak_ZpetNaKm_VratiPuvodniHodnotu(double km)
    {
        // "round-trip" test: převod tam a zpět musí dát původní číslo
        double zpet = P03_Prevodnik.MileNaKm(P03_Prevodnik.KmNaMile(km));
        Assert.Equal(km, zpet, precision: 9);
    }
}
