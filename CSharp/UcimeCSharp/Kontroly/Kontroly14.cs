using UcimeCSharp.Engine;

namespace UcimeCSharp.Kontroly;

/// <summary>Kontrola cvičení 14 – praktická část k zápočtu a zkoušce.</summary>
public static class Kontrola14
{
    private static List<Cv14.Zamestnanec> Firma() => new()
    {
        new Cv14.Programator("Petr", 40000m, 10),   // 43 000
        new Cv14.Manazer("Jana", 50000m, 2),        // 54 000
        new Cv14.Programator("Adam", 35000m, 0),    // 35 000
    };

    /// <summary>Skupiny úloh: číslo, název, vysvětlení (co se procvičuje a nejčastější chyba).</summary>
    public static readonly (int Cislo, string Nazev, string Vysvetleni)[] Skupiny =
    {
        (1, "Cykly (while, do-while)",
            "while testuje podmínku PŘED tělem (může proběhnout 0×), do-while až PO těle (vždy aspoň 1×). Nejčastější chyba: nepočítáš průchod, při kterém se podmínka už nesplní, nebo zapomeneš počítadlo zvyšovat uvnitř cyklu."),
        (2, "Předání odkazem (ref)",
            "Bez ref metoda dostane KOPII a původní proměnná se nezmění. S ref pracuje metoda přímo s proměnnou volajícího. ref musí být v hlavičce metody i při volání: UmocniNaDruhou(ref x)."),
        (3, "Přetěžování metod",
            "Přetížení = stejné jméno, jiné parametry (počet nebo typy). Kompilátor vybere verzi podle argumentů. params int[] vezme libovolný počet čísel, i žádné."),
        (4, "Abstraktní třída, dědění, polymorfismus",
            "abstract třída nejde vytvořit pomocí new, abstract metoda nemá tělo a potomek ji MUSÍ přepsat (override). Konstruktor potomka volá předka přes : base(...). Polymorfismus = volám Mzda() na typu předka a vykoná se verze potomka. Konstruktory se nedědí!"),
        (5, "LINQ – dotazová syntaxe",
            "Pořadí: from … where … orderby … select …. Dotaz začíná klauzulí from a končí select (nebo group). Výsledek je odložený, ToList() ho provede."),
        (6, "Rozhraní",
            "Rozhraní říká, CO třída umí. Implementující třída musí mít všechny jeho členy veřejné. Práce přes rozhraní (IObrazec) umožňuje zpracovat různé třídy stejně."),
        (7, "Struktura (struct)",
            "struct je hodnotový typ: přiřazením se kopíruje a nelze z něj dědit. Hodí se pro malé jednoduché typy (bod, barva)."),
        (8, "Delegát",
            "Delegát je typ odkazující na metodu s danou signaturou. Lambda (a, b) => a + b je krátký zápis metody. Delegát můžeš předat jako parametr i vrátit z metody."),
        (9, "Událost (event)",
            "Událost vyvolává odesílatel přes Invoke, posluchači se přihlašují operátorem +=. Zápis ?. zajistí, že se při nulovém počtu posluchačů nic nestane. Pozor na podmínku: překročení znamená > Limit, ne >=."),
        (10, "Generika",
            "T je zástupný typ. where T : IComparable<T> dovolí volat CompareTo. Zásobník je LIFO (poslední dovnitř, první ven) – Pop bere z konce seznamu. Pop/Peek na prázdném zásobníku → InvalidOperationException."),
        (11, "try / catch / finally",
            "catch chytá konkrétní výjimku, finally proběhne VŽDY (i po return a i po chybě). Proto se hodí na úklid a počítadla."),
    };

    /// <summary>Spustí jen skupinu úloh (null = všechny).</summary>
    public static int? Skupina { get; set; }

    private static bool Chci(int n) => Skupina == null || Skupina == n;

    public static void Spust(Tester t)
    {
        if (Chci(1))
        {
        // 1) cykly
            t.Over("PocetPruchoduWhile(0, 10, 3) = 4", () => Cv14.PocetPruchoduWhile(0, 10, 3), 4);
            t.Over("PocetPruchoduWhile(0, 10, 1) = 10", () => Cv14.PocetPruchoduWhile(0, 10, 1), 10);
            t.Over("PocetPruchoduWhile(20, 10, 1) = 0 (while nemusí proběhnout ani jednou)", () => Cv14.PocetPruchoduWhile(20, 10, 1), 0);
            t.Over("PocetPruchoduDoWhile(9, 10) = 2", () => Cv14.PocetPruchoduDoWhile(9, 10), 2);
            t.Over("PocetPruchoduDoWhile(50, 10) = 1 (do-while proběhne vždy aspoň jednou)", () => Cv14.PocetPruchoduDoWhile(50, 10), 1);
        }

        if (Chci(2))
        {
        // 2) ref
            t.Over("int x = 6; UmocniNaDruhou(ref x) → x = 36", () => { int x = 6; Cv14.UmocniNaDruhou(ref x); return x; }, 36);
            t.Over("int x = -3; UmocniNaDruhou(ref x) → x = 9", () => { int x = -3; Cv14.UmocniNaDruhou(ref x); return x; }, 9);
        }

        if (Chci(3))
        {
        // 3) přetěžování
            t.Over("Secti(2, 3) = 5 (int)", () => Cv14.Secti(2, 3), 5);
            t.Over("Secti(1.5, 2.25) = 3.75 (double)", () => Cv14.Secti(1.5, 2.25), 3.75);
            t.Over("Secti(1, 2, 3, 4) = 10 (params)", () => Cv14.Secti(1, 2, 3, 4), 10);
            t.Over("Secti() = 0", () => Cv14.Secti(), 0);
        }

        if (Chci(4))
        {
        // 4) abstraktní třída, dědění, polymorfismus
            t.OverPlati("Zamestnanec je abstraktní třída", () => typeof(Cv14.Zamestnanec).IsAbstract, "třída Zamestnanec má být abstract");
            t.Over("Programator(\"Petr\", 40000, 10).Mzda() = 43000", () => new Cv14.Programator("Petr", 40000m, 10).Mzda(), 43000m);
            t.Over("Manazer(\"Jana\", 50000, 2).Mzda() = 54000", () => new Cv14.Manazer("Jana", 50000m, 2).Mzda(), 54000m);
            t.Over("Programator.Popis() (zděděný)", () => new Cv14.Programator("Petr", 40000m, 10).Popis(), "Petr: 43000 Kč");
            t.Over("Manazer.Popis() (přepsaný, volá base.Popis())", () => new Cv14.Manazer("Jana", 50000m, 2).Popis(), "Jana: 54000 Kč (tým: 2)");
            t.Over("Polymorfismus: Zamestnanec z = new Manazer(…); z.Popis()",
                () => { Cv14.Zamestnanec z = new Cv14.Manazer("Jana", 50000m, 2); return z.Popis(); }, "Jana: 54000 Kč (tým: 2)");
            t.OverVyjimku<ArgumentException>("Programator(\"\", …) vyhodí ArgumentException", () => new Cv14.Programator("", 1000m, 0));
            t.OverVyjimku<ArgumentException>("Manazer(…, -1, …) vyhodí ArgumentException", () => new Cv14.Manazer("Jana", -1m, 0));
            t.Over("CelkoveMzdy(firma) = 132000", () => Cv14.CelkoveMzdy(Firma()), 132000m);
        }

        if (Chci(5))
        {
        // 5) LINQ
            t.Over("JmenaSMzdouNad(firma, 40000)", () => Cv14.JmenaSMzdouNad(Firma(), 40000m), new List<string> { "Jana", "Petr" });
            t.Over("JmenaSMzdouNad(firma, 100000) = prázdný seznam", () => Cv14.JmenaSMzdouNad(Firma(), 100000m), new List<string>());
        }

        if (Chci(6))
        {
        // 6) rozhraní
            t.Over("Ctverec(3).Obsah() = 9", () => new Cv14.Ctverec(3).Obsah(), 9.0);
            t.Over("PravouhlyTrojuhelnik(3, 4).Obsah() = 6", () => new Cv14.PravouhlyTrojuhelnik(3, 4).Obsah(), 6.0);
            t.Over("NejvetsiObrazec([čtverec 2, trojúhelník 3×4]).Nazev", () =>
                Cv14.NejvetsiObrazec(new() { new Cv14.Ctverec(2), new Cv14.PravouhlyTrojuhelnik(3, 4) })?.Nazev, "trojúhelník");
            t.Over("NejvetsiObrazec([]) = null", () => Cv14.NejvetsiObrazec(new()), null);
        }

        if (Chci(7))
        {
        // 7) struktura
            t.Over("Bod(0,0).VzdalenostOd(Bod(3,4)) = 5", () => new Cv14.Bod(0, 0).VzdalenostOd(new Cv14.Bod(3, 4)), 5.0);
            t.OverPlati("Bod je struktura (hodnotový typ)", () => typeof(Cv14.Bod).IsValueType, "Bod má být struct");
        }

        if (Chci(8))
        {
        // 8) delegát
            t.Over("Proved((a, b) => a * b, 6, 7) = 42", () => Cv14.Proved((a, b) => a * b, 6, 7), 42);
            t.Over("VyberOperaci('+')(2, 3) = 5", () => Cv14.VyberOperaci('+')(2, 3), 5);
            t.Over("VyberOperaci('-')(2, 3) = -1", () => Cv14.VyberOperaci('-')(2, 3), -1);
            t.Over("Proved(VyberOperaci('*'), 6, 7) = 42", () => Cv14.Proved(Cv14.VyberOperaci('*'), 6, 7), 42);
            t.OverVyjimku<ArgumentException>("VyberOperaci('?') vyhodí ArgumentException", () => Cv14.VyberOperaci('?'));
        }

        if (Chci(9))
        {
        // 9) událost
            t.Over("Teplomer: událost přijde jen nad limitem", () =>
            {
                var teplomer = new Cv14.Teplomer { Limit = 30 };
                var prijato = new List<double>();
                teplomer.PrekrocenaTeplota += (odesilatel, teplota) => prijato.Add(teplota);
                teplomer.Zmer(25); teplomer.Zmer(35); teplomer.Zmer(30); teplomer.Zmer(31.5);
                return prijato;
            }, new List<double> { 35, 31.5 });
            t.Over("Teplomer: PocetMereni počítá všechna měření", () =>
            {
                var teplomer = new Cv14.Teplomer();
                teplomer.Zmer(10); teplomer.Zmer(40);
                return teplomer.PocetMereni;
            }, 2);
            t.Over("Teplomer bez posluchače nespadne", () => { var tp = new Cv14.Teplomer(); tp.Zmer(99); return tp.PocetMereni; }, 1);
        }

        if (Chci(10))
        {
        // 10) generika
            t.Over("Max(3, 7) = 7", () => Cv14.Max(3, 7), 7);
            t.Over("Max(2.5, -1.0) = 2.5", () => Cv14.Max(2.5, -1.0), 2.5);
            t.Over("Max(\"jablko\", \"hruška\") = \"jablko\"", () => Cv14.Max("jablko", "hruška"), "jablko");
            t.Over("Zasobnik: Push 1, 2, 3 → Pop = 3 (LIFO)", () => { var z = new Cv14.Zasobnik<int>(); z.Push(1); z.Push(2); z.Push(3); return z.Pop(); }, 3);
            t.Over("Zasobnik: po Push 1, 2 a Pop je Pocet = 1", () => { var z = new Cv14.Zasobnik<string>(); z.Push("a"); z.Push("b"); z.Pop(); return z.Pocet; }, 1);
            t.Over("Zasobnik: Peek prvek neodebere", () => { var z = new Cv14.Zasobnik<string>(); z.Push("a"); z.Peek(); return z.Pocet; }, 1);
            t.OverVyjimku<InvalidOperationException>("Zasobnik: Pop na prázdném → InvalidOperationException", () => new Cv14.Zasobnik<int>().Pop());
        }

        if (Chci(11))
        {
        // 11) výjimky
            t.Over("Vydel(10, 2) = \"5\"", () => Cv14.Vydel(10, 2), "5");
            t.Over("Vydel(1, 0) = \"nelze dělit nulou\"", () => Cv14.Vydel(1, 0), "nelze dělit nulou");
            t.Over("finally proběhne vždy: 2× Vydel → PocetDeleni + 2", () =>
            {
                int pred = Cv14.PocetDeleni;
                Cv14.Vydel(4, 2); Cv14.Vydel(4, 0);
                return Cv14.PocetDeleni - pred;
            }, 2);
        }
    }
}
