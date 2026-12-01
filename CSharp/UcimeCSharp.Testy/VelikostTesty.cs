using UcimeCSharp.Projekty;
using Xunit;

namespace UcimeCSharp.Testy;

public class VelikostTesty
{
    [Theory]
    [InlineData(0, "0 B")]
    [InlineData(1023, "1023 B")]
    [InlineData(1024, "1 KB")]
    [InlineData(1536, "1.5 KB")]
    [InlineData(1024L * 1024 * 1024, "1 GB")]
    public void Velikost_FormatujeSpravneJednotky(long bajty, string ocekavane)
    {
        // Výstup závisí na jazyku Windows (1,5 vs 1.5) → porovnáme bez ohledu na oddělovač.
        string vysledek = P08_Pruzkumnik.Velikost(bajty).Replace(',', '.');
        Assert.Equal(ocekavane, vysledek);
    }
}
