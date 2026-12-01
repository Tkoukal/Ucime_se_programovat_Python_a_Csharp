# Jak začít s Python verzí

## 1. Co potřebuješ
- **Visual Studio 2022** s workloadem **Python development** (Visual Studio Installer → Modify → zaškrtnout).
- **Python 3.10 nebo novější** z [python.org](https://www.python.org/downloads/) – při instalaci zaškrtni
  *Add python.exe to PATH*. (Instalátor z python.org obsahuje i **tkinter** pro okenní aplikace.)
- Aplikace **nepotřebuje žádné další balíčky**. Jen pro testy (lekce 18) se hodí `pytest`.

## 2. Otevření a spuštění
1. Dvojklik na `UcimePython.sln`.
2. V Solution Exploreru je `main.py` **tučně** = spouštěcí soubor. Když není: pravým na něj → **Set as Startup File**.
3. **F5** – spustí se konzolová učebnice. Začni volbou **2) Pokračovat** (otevře lekci 1).

> Pokud VS hlásí, že nemá Python: okno **Python Environments** (Ctrl+K, Ctrl+`) → vyber nainstalovaný Python
> a dej **Make this the default environment for new projects**.

## 3. Jak se učit
1. Lekci projdi klávesou **P** (postupně: teorie → ukázky → kvíz → cvičení).
2. U ukázky zmáčkni **Enter** a krokuj šipkami → / ← (A = automatické přehrávání). Kód se opravdu spouští, takže
   vidíš skutečné hodnoty proměnných – přesně jako v debuggeru.
3. Cvičení: otevři soubor ve složce `cviceni` (např. `cv01.py`), smaž `raise NotImplementedError` a napiš řešení.
   **Ulož (Ctrl+S)** a v lekci dej **K** (nebo hlavní menu → **4**). Aplikaci **není potřeba restartovat** –
   kontrola si soubor načte znovu.
4. Nefunguje to? Dej breakpoint (**F9**) do své funkce, spusť aplikaci přes **F5**, v menu kontrol zapni **D**
   a spusť kontrolu. Debugger se zastaví – **F5** tě dovede na tvůj breakpoint, dál krokuj **F10/F11**.
5. Každý den si dej **3) Opakování**.
6. Rychlé zkoušení kódu: **Interactive Window** (Alt+I). Označený kód v editoru pošleš do něj přes **Ctrl+E, E**.

## 4. Okenní aplikace (tkinter)
- Hlavní menu → **7**, nebo pravým na `gui/__main__.py` → **Set as Startup File** → F5.
- Rozcestník nabídne ukázky G01–G07 a cvičení **G08 BMI kalkulačka** (`gui/g08_cviceni_bmi.py`) – to dokončíš sám.
- Každou ukázku jde spustit i samostatně (Set as Startup File na jejím souboru).
- Visual Studio pro tkinter **nemá vizuální designer** (ten je jen pro C# WinForms). Okna se píšou kódem –
  lekce 14 vysvětluje proč a jaké jsou alternativy (Qt Designer pro PySide6).

## 5. Unit testy (pytest)
1. Okno **Python Environments** → tvůj Python → **Packages** → napiš `pytest` → Install.
2. Pravým na projekt → **Properties → Test**: framework **pytest** (už je přednastavený).
3. **Test → Test Explorer** → **Run All**. Testy jsou ve složce `testy`.
   `test_moje_bmi.py` jsou testy tvého GUI cvičení – dokud ho nedoplníš, jsou přeskočené.
- V terminálu (View → Terminal) ve složce `UcimePython`: `python -m pytest`
- Na firemní síti může být instalace přes pip zablokovaná. Aplikace sama pytest **nepotřebuje** – vše ostatní běží jen se standardní knihovnou Pythonu. Pro pip přes proxy: `pip install --proxy http://DOMENA\uzivatel@adresa-proxy:port pytest`, nebo se zeptej IT.

## 6. Parametry příkazové řádky
Nastavíš je v **Properties → Debug → Script Arguments**, nebo v terminálu ve složce `UcimePython`:
```
python main.py kontrola            všechna cvičení
python main.py kontrola 3          jen cvičení 3
python main.py kontrola --reseni   kontrola vzorových řešení (složka reseni)
python main.py overit-lekce        kontrola formátu lekcí a že všechny ukázky jdou spustit
python -m gui                      okenní ukázky
```

## 7. Kde je uložený postup
`%APPDATA%\UcimePython\postup.json` – smazáním začneš od nuly. Projekty ukládají svá data do domovské složky
(`C:\Users\<jméno>\UcimePython_*.csv/json/xml`), ukázková data ve složce `data` zůstanou netknutá.
