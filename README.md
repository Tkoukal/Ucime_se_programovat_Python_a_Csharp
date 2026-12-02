# Učíme se programovat – osobní učitel C# a Pythonu pro Visual Studio

Interaktivní kurz, který běží **přímo ve Visual Studiu**. Neučí jen syntaxi – vede tě od prvního `print` až po
databáze, testy, GUI a čistý kód, tedy **od úplného začátečníka po začínajícího mediora**.

Každý jazyk má vlastní aplikaci, ale **stejnou osnovu**: C# a Python jdou krok za krokem stejnými tématy, takže je můžeš
srovnávat (a později přidat další jazyk – viz níže).

| | C# | Python |
|---|---|---|
| Solution | `CSharp/UcimeCSharp.sln` | `Python/UcimePython.sln` |
| Konzolová učebnice | `UcimeCSharp` (.NET 8) | `UcimePython` (Python 3.10+) |
| Okenní aplikace | `UcimeCSharp.Gui` – WinForms, **navrženo v designeru** | `gui/` – tkinter |
| Unit testy | `UcimeCSharp.Testy` (xUnit) | `testy/` (pytest) |
| Návod | [CSharp/JAK_ZACIT.md](CSharp/JAK_ZACIT.md) | [Python/JAK_ZACIT.md](Python/JAK_ZACIT.md) |

## Co v tom je

- **22 lekcí** v pěti úrovních: Základy → Pokročilé základy → Praxe → GUI → Směr medior.
  Každá lekce: teorie, tipy k Visual Studiu, ukázky, kvíz a cvičení.
- **Přehrávač kódu krok za krokem** – šipkami (←/→) procházíš ukázku řádek po řádku a vidíš proměnné
  (jako okno Locals v debuggeru), výstup a vysvětlení. V Pythonu se kód opravdu spouští a hodnoty se zaznamenávají
  automaticky.
- **Kvízy s chytrým opakováním** (Leitnerovy krabičky: 0, 1, 3, 7, 14, 30 dní) – co neumíš, vrací se častěji.
- **13 cvičení s automatickou kontrolou**. Píšeš kód do připravených souborů, aplikace ho otestuje a řekne,
  co nefunguje – včetně souboru a řádku, kde to spadlo. Cvičení 8 je **schválně rozbitý kód** na trénink debuggeru.
- **8 projektů od nejlehčího po nejtěžší** (kalkulačka → hádání čísla → převodník → šibenice → správce úkolů →
  evidence výdajů v CSV → knihovna v XML → průzkumník složek). Nejdřív napíšeš sám, pak porovnáš se vzorem.
- **7 okenních aplikací + cvičení** (pozdrav, kalkulačka, převodník, poznámkový blok, galerie komponent
  „která komponenta co dělá“, správce úkolů, prohlížeč dat).
- **Kuchařka „co potřebuji?“** – 40 receptů: CSV, XML, JSON, soubory, složky, registry, procesy, datum, GUI, databáze,
  API, logování… Hledá se i bez diakritiky.
- **Statistiky a série dní** – postup se ukládá do `%APPDATA%`.

## Osnova (stejná pro oba jazyky)

| # | Lekce | Úroveň | Cvičení / projekt |
|---|---|---|---|
| 1 | Visual Studio, první program, proměnné | Základy | Cv 1, P1 Kalkulačka |
| 2 | Podmínky | Základy | Cv 2 |
| 3 | Cykly | Základy | Cv 3, P2 Hádání čísla |
| 4 | Kolekce | Základy | Cv 4, P4 Šibenice |
| 5 | Metody / funkce | Základy | Cv 5, P3 Převodník |
| 6 | Práce s textem | Základy | Cv 6 |
| 7 | Výjimky | Základy | Cv 7 |
| 8 | **Debugování** | Pokročilé základy | Cv 8 – najdi chyby |
| 9 | Třídy a objekty | Pokročilé základy | Cv 9, P5 Správce úkolů |
| 10 | LINQ / comprehensions | Pokročilé základy | Cv 10 |
| 11 | Soubory, CSV, JSON | Praxe | Cv 11, P6 Evidence výdajů |
| 12 | XML | Praxe | Cv 12, P7 Knihovna |
| 13 | Windows a standardní knihovna | Praxe | Cv 13, P8 Průzkumník |
| 14 | GUI – první okna (C#: designer) | Praxe | GUI 1–3 |
| 15 | GUI pokročile | Praxe | GUI 4–7 |
| 16 | Rozhraní, generika, moduly | Směr medior | |
| 17 | Async a web API | Směr medior | |
| 18 | Unit testy | Směr medior | testovací projekt |
| 19 | Databáze (SQL, EF Core / SQLAlchemy) | Směr medior | |
| 20 | Čistý kód, SOLID, DI | Směr medior | |
| 21 | Git, balíčky, nasazení | Směr medior | |
| 22 | Závěrečný projekt: Domácí účetnictví | Směr medior | portfolio projekt |

## Struktura složek

```
UcimeProgramovat/
├─ README.md                 ← tento soubor
├─ Nastroje/                 ← pomocné skripty pro autora kurzu (generování cvičení, .pyproj)
├─ CSharp/
│  ├─ UcimeCSharp.sln
│  ├─ JAK_ZACIT.md
│  ├─ UcimeCSharp/           ← konzolová učebnice
│  │  ├─ Lekce/*.txt         ← lekce (sdílený formát, viz Lekce/_FORMAT.txt)
│  │  ├─ Cviceni/  Reseni/   ← tvoje cvičení / vzorová řešení
│  │  ├─ Kontroly/           ← automatické testy cvičení
│  │  ├─ Projekty/           ← 8 vzorových programů
│  │  ├─ Engine/             ← "motor" učebnice (parser, přehrávač, kvíz, opakování, tester)
│  │  ├─ Data/               ← ukázková CSV a XML
│  │  └─ Kucharka.txt
│  ├─ UcimeCSharp.Gui/       ← WinForms (formuláře s .Designer.cs)
│  └─ UcimeCSharp.Testy/     ← xUnit
└─ Python/
   ├─ UcimePython.sln
   ├─ JAK_ZACIT.md
   └─ UcimePython/
      ├─ main.py             ← spouštěcí soubor (F5)
      ├─ lekce/ cviceni/ reseni/ kontroly/ projekty/ data/ kucharka.txt
      ├─ ucime/              ← "motor" učebnice
      ├─ gui/                ← tkinter ukázky (python -m gui)
      └─ testy/              ← pytest
```

## Jak přidat další jazyk (JavaScript, web…)

Kurz je postavený tak, aby se další jazyk přidal **bez přepisování** existujících částí:

1. **Lekce jsou obyčejné textové soubory** ve sdíleném formátu (`_FORMAT.txt`: `@nazev`, `=== TEORIE`, `=== UKAZKA`,
   `=== KVIZ`, `=== CVICENI`…). Formát nezávisí na jazyce – nový jazyk dostane vlastní složku `lekce/`
   se stejnou osnovou, jen s jinými příklady. Témata 1–13 se dají většinou převzít a přeložit do nového jazyka.
2. **Motor učebnice** (parser lekcí, přehrávač, kvíz, opakování, tester, kuchařka) je v každém jazyce malý samostatný
   balíček (`Engine/` v C#, `ucime/` v Pythonu – oba mají ~1 200 řádků). Pro JavaScript se napíše `ucime/` v Node.js
   podle stejných rozhraní; Python verze je nejkratší předloha.
3. **Cvičení** se píšou jako vzorová řešení se značkami `▼ řešení` / `▲` a zadání se vygenerují skriptem
   `Nastroje/gen_cviceni.py` (už umí `cs`, `py` i `js`).
4. **Kontroly** jsou jen volání `over(popis, funkce, očekávaná hodnota)` – stejné API ve všech jazycích.
5. Nový jazyk = nová složka vedle `CSharp/` a `Python/` (např. `JavaScript/UcimeJavaScript/`) s vlastní solution
   nebo složkou pro VS Code. Pro web (HTML/CSS/JS) může „konzole“ běžet v prohlížeči a cvičení kontrolovat přes
   Node.js nebo testy v prohlížeči.

## Licence a obsah

Veškerý text, příklady a kód jsou původní, napsané pro tento kurz.


## Škola: zápočet a zkouška (C#)
V hlavním menu volba **8) Škola**: tahák, cvičný zápočet (20 otázek), zkouška (30 otázek), praktická část (cvičení 14 s automatickou kontrolou) a historie výsledků. Otázky vycházejí z témat školních podkladů a z typů úloh minulých variant; texty jsou v `CSharp/UcimeCSharp/Skola/`.

### Školní část – novinky
- V testu se dá **vrátit zpět** a změnit odpověď (konzole: ← / Backspace, souhrn před odevzdáním; okno: seznam otázek vlevo).
- Po vyhodnocení **rozbor chyb** (tvoje odpověď, správná odpověď, vysvětlení) a **opakování jen chybných otázek** dokola.
- **Procvičování** s okamžitým vysvětlením a volba **„Jen to, co se nepovedlo"** (pamatuje si chyby z minula).
- **Praktická část** po skupinách úloh: kontrolu každé skupiny můžeš spouštět opakovaně, u chyby dostaneš nápovědu a můžeš si zobrazit **vzorové řešení s vysvětlením** (v konzoli `R 4`).
- **Okenní verze** (Windows): v projektu `UcimeCSharp.Gui` první položka „Škola – zápočet a zkouška" (záložky Test, Praktická část, Tahák).
