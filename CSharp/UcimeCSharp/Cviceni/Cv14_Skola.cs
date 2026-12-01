namespace UcimeCSharp.Cviceni;

/// <summary>
/// Cvičení 14 – Škola: praktická část k zápočtu a zkoušce (komponentová tvorba v C#).
/// Každá úloha procvičuje jedno téma, které se u zápočtu / zkoušky objevuje:
/// cykly, předávání parametrů (ref), přetěžování, abstraktní třída + dědění + polymorfismus,
/// rozhraní, struktura, delegát, událost, generika, LINQ (query syntax) a výjimky.
///
/// Postup: smaž řádek s TODO, napiš kód, ulož (Ctrl+S) a v aplikaci dej
/// "8) Škola" → "Praktická část" (nebo Kontrola cvičení → 14).
/// </summary>
public static class Cv14
{
    // ───────────────────────── 1) Cykly ─────────────────────────

    /// <summary>
    /// Vrať, kolikrát proběhne tělo cyklu:
    ///     int i = start;  while (i &lt; limit) { i += krok; }
    /// Příklad: (0, 10, 3) → 4   (i = 0, 3, 6, 9 → pak 12 a konec).
    /// Tip: opravdu ten cyklus napiš a počítej průchody proměnnou "pocet".
    /// </summary>
    public static int PocetPruchoduWhile(int start, int limit, int krok)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Vrať, kolikrát proběhne tělo cyklu:
    ///     int i = start;  do { i++; } while (i &lt;= limit);
    /// Příklad: (9, 10) → 2.  Pozor: do-while proběhne VŽDY aspoň jednou, i pro (50, 10) → 1.
    /// </summary>
    public static int PocetPruchoduDoWhile(int start, int limit)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    // ───────────────── 2) Předávání parametru odkazem (ref) ─────────────────

    /// <summary>
    /// Umocni proměnnou volajícího na druhou. Díky "ref" se změna projeví i venku:
    ///     int x = 6; UmocniNaDruhou(ref x);  // x je teď 36
    /// </summary>
    public static void UmocniNaDruhou(ref int x)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    // ───────────────────── 3) Přetěžování metod (overloading) ─────────────────────

    /// <summary>Součet dvou celých čísel.</summary>
    public static int Secti(int a, int b)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Součet dvou desetinných čísel (stejné jméno, jiné typy parametrů = přetížení).</summary>
    public static double Secti(double a, double b)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Součet libovolného počtu čísel: Secti(1, 2, 3, 4) → 10. Bez čísel → 0.</summary>
    public static int Secti(params int[] cisla)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    // ──────────── 4) Abstraktní třída, dědění, polymorfismus ────────────

    /// <summary>
    /// Abstraktní předek: nejde z něj vytvořit instanci (new Zamestnanec() neprojde),
    /// ale definuje společný stav (Jmeno, Zaklad) i chování (Popis) pro všechny potomky.
    /// </summary>
    public abstract class Zamestnanec
    {
        public string Jmeno { get; }
        public decimal Zaklad { get; }

        /// <summary>Konstruktor: ulož jméno a základ. Prázdné jméno nebo záporný základ → ArgumentException.</summary>
        protected Zamestnanec(string jmeno, decimal zaklad)
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }

        /// <summary>Každý potomek si mzdu počítá po svém (abstraktní metoda = bez těla).</summary>
        public abstract decimal Mzda();

        /// <summary>Text ve tvaru "Eva: 45000 Kč". Potomci ho mohou přepsat (virtual).</summary>
        public virtual string Popis()
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }
    }

    /// <summary>Programátor: mzda = základ + 300 Kč za každou hodinu přesčasu.</summary>
    public class Programator : Zamestnanec
    {
        public int Prescasy { get; }

        public Programator(string jmeno, decimal zaklad, int prescasy) : base(jmeno, zaklad)
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }

        public override decimal Mzda()
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }
    }

    /// <summary>
    /// Manažer: mzda = základ + 2000 Kč za každého podřízeného.
    /// Popis() přepiš tak, aby za text předka (base.Popis()) přidal " (tým: N)".
    /// Příklad: "Jana: 54000 Kč (tým: 2)".
    /// </summary>
    public class Manazer : Zamestnanec
    {
        public int Podrizenych { get; }

        public Manazer(string jmeno, decimal zaklad, int podrizenych) : base(jmeno, zaklad)
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }

        public override decimal Mzda()
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }

        public override string Popis()
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }
    }

    /// <summary>
    /// Polymorfismus v praxi: sečti mzdy všech zaměstnanců. Neřeš, jestli je to programátor
    /// nebo manažer – zavolej Mzda() a každý objekt odpoví "po svém".
    /// </summary>
    public static decimal CelkoveMzdy(List<Zamestnanec> zamestnanci)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    // ───────────────── 5) LINQ – dotazová syntaxe (query syntax) ─────────────────

    /// <summary>
    /// Jména zaměstnanců, jejichž mzda je VĚTŠÍ než limit, seřazená podle abecedy.
    /// Napiš to dotazovou syntaxí:  from z in … where … orderby … select …
    /// </summary>
    public static List<string> JmenaSMzdouNad(List<Zamestnanec> zamestnanci, decimal limit)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    // ───────────────────────── 6) Rozhraní ─────────────────────────

    /// <summary>Rozhraní = jen "smlouva" (co musí třída umět), bez implementace. Název začíná na I.</summary>
    public interface IObrazec
    {
        string Nazev { get; }
        double Obsah();
    }

    /// <summary>Čtverec implementuje IObrazec. Nazev = "čtverec".</summary>
    public class Ctverec : IObrazec
    {
        public double Strana { get; }
        public Ctverec(double strana) { Strana = strana; }

        public string Nazev => "čtverec";

        public double Obsah()
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }
    }

    /// <summary>Pravoúhlý trojúhelník s odvěsnami a, b. Nazev = "trojúhelník", obsah = a·b/2.</summary>
    public class PravouhlyTrojuhelnik : IObrazec
    {
        public double A { get; }
        public double B { get; }
        public PravouhlyTrojuhelnik(double a, double b) { A = a; B = b; }

        public string Nazev => "trojúhelník";

        public double Obsah()
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }
    }

    /// <summary>Vrať obrazec s největším obsahem (prázdný seznam → null). Pracuj jen s rozhraním IObrazec.</summary>
    public static IObrazec? NejvetsiObrazec(List<IObrazec> obrazce)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    // ───────────────────────── 7) Struktura (struct) ─────────────────────────

    /// <summary>
    /// Struktura = hodnotový typ. Při přiřazení (b = a) se celá zkopíruje,
    /// takže změna kopie NEZMĚNÍ originál. Ze struktury nejde dědit.
    /// </summary>
    public struct Bod
    {
        public double X;
        public double Y;
        public Bod(double x, double y) { X = x; Y = y; }

        /// <summary>Vzdálenost dvou bodů: √((x1−x2)² + (y1−y2)²). Bod(0,0) a Bod(3,4) → 5.</summary>
        public double VzdalenostOd(Bod jiny)
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }
    }

    // ───────────────────────── 8) Delegát ─────────────────────────

    /// <summary>Delegát = datový typ, který odkazuje na metodu s danou signaturou (int, int) → int.</summary>
    public delegate int Operace(int a, int b);

    /// <summary>Zavolej předanou metodu (delegát) s čísly a, b a vrať výsledek.</summary>
    public static int Proved(Operace operace, int a, int b)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Podle znaku vrať metodu (delegát): '+' sčítá, '-' odčítá, '*' násobí.
    /// Jiný znak → ArgumentException.   Použití: VyberOperaci('*')(6, 7) → 42.
    /// </summary>
    public static Operace VyberOperaci(char znak)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    // ───────────────────────── 9) Událost (event) ─────────────────────────

    /// <summary>
    /// Teploměr hlásí událostí, že teplota překročila limit.
    /// Kdo se přihlásí (teplomer.PrekrocenaTeplota += …), dostane naměřenou hodnotu.
    /// </summary>
    public class Teplomer
    {
        public double Limit { get; set; } = 30;

        /// <summary>Událost: oznámení "něco se stalo". Druhý parametr = naměřená teplota.</summary>
        public event EventHandler<double>? PrekrocenaTeplota;

        /// <summary>Počet všech měření (i těch pod limitem).</summary>
        public int PocetMereni { get; private set; }

        /// <summary>Zvyš PocetMereni a pokud je teplota VĚTŠÍ než Limit, vyvolej událost PrekrocenaTeplota.</summary>
        public void Zmer(double teplota)
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }
    }

    // ───────────────────────── 10) Generika ─────────────────────────

    /// <summary>
    /// Generická metoda: funguje pro int, double, string… pro cokoliv porovnatelného.
    /// Vrať větší z hodnot (pomocí a.CompareTo(b)). Max(3, 7) → 7, Max("jablko", "hruška") → "jablko".
    /// </summary>
    public static T Max<T>(T a, T b) where T : IComparable<T>
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Generický zásobník (LIFO – poslední dovnitř, první ven). Uvnitř použij List&lt;T&gt;.
    /// Pop/Peek na prázdném zásobníku → InvalidOperationException.
    /// </summary>
    public class Zasobnik<T>
    {
        private readonly List<T> _prvky = new();

        public int Pocet => _prvky.Count;

        /// <summary>Vlož prvek na vrchol.</summary>
        public void Push(T prvek)
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }

        /// <summary>Odeber a vrať prvek z vrcholu.</summary>
        public T Pop()
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }

        /// <summary>Vrať prvek z vrcholu, ale neodebírej ho.</summary>
        public T Peek()
        {
            throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
        }
    }

    // ───────────────────── 11) Výjimky: try / catch / finally ─────────────────────

    /// <summary>
    /// Vyděl a / b a vrať výsledek jako text, např. "5".
    /// Při dělení nulou výjimku CHYŤ (catch DivideByZeroException) a vrať "nelze dělit nulou".
    /// V bloku finally VŽDY zvyš počítadlo PocetDeleni (proběhne i po chybě i po return!).
    /// </summary>
    public static string Vydel(int a, int b)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Kolikrát byla zavolána metoda Vydel (počítá se ve finally).</summary>
    public static int PocetDeleni { get; set; }
}
