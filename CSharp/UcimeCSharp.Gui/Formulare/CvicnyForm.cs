namespace UcimeCSharp.Gui;

/// <summary>
/// TVOJE CVIČENÍ (lekce 14). Otevři tento formulář v návrháři: dvojklik na CvicnyForm.cs v Solution Exploreru.
///
/// Zadání – "Kalkulačka BMI":
///  1) Smaž popisek lblZadani (vyber ho a Delete).
///  2) Z Toolboxu (Ctrl+Alt+X) přetáhni: 2× Label, 2× NumericUpDown, 1× Button, 1× Label na výsledek.
///  3) V Properties (F4) nastav (Name): nudVyska, nudVaha, btnSpocitat, lblVysledek a texty popisků.
///     nudVyska: Minimum 100, Maximum 250, Value 175. nudVaha: Minimum 30, Maximum 300, Value 70, DecimalPlaces 1.
///  4) Dvojklik na tlačítko → napiš výpočet: BMI = váha / (výška v metrech)².
///  5) Do lblVysledek vypiš BMI na 1 desetinné místo a slovní hodnocení
///     (&lt; 18,5 podváha, &lt; 25 norma, &lt; 30 nadváha, jinak obezita). Podle hodnocení změň ForeColor.
///  6) Bonus: počítej rovnou při změně hodnot (událost ValueChanged), tlačítko pak smaž.
///  7) Bonus 2: nastav formuláři AcceptButton, FormBorderStyle = FixedDialog, StartPosition = CenterParent.
/// Spuštění: nastav projekt UcimeCSharp.Gui jako startovací (pravým → Set as Startup Project) → F5 → "Tvoje cvičení".
/// </summary>
public partial class CvicnyForm : Form
{
    public CvicnyForm()
    {
        InitializeComponent();
    }

    // Sem přijdou tvoje obsluhy událostí (vytvoří je dvojklik v návrháři).
}
