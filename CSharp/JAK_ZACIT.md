# Jak začít s C# verzí

## 1. Co potřebuješ
- **Visual Studio 2022** (zdarma Community) s workloadem **.NET desktop development**.
- .NET 8 SDK (instaluje se s workloadem).

## 2. Otevření a spuštění
1. Dvojklik na `UcimeCSharp.sln` (nebo ve VS: File → Open → Project/Solution).
2. V Solution Exploreru musí být **tučně** projekt `UcimeCSharp`. Když není: pravým na něj → **Set as Startup Project**.
3. **F5** – spustí se konzolová učebnice. Začni volbou **2) Pokračovat** (otevře lekci 1).

> Konzolová učebnice (`UcimeCSharp`) a okna (`UcimeCSharp.Gui`) nepotřebují **žádné balíčky** a sestaví se i bez internetu.
> Cílí automaticky na tu verzi .NET, kterou máš nainstalovanou (8, 9, 10…), takže se nic nestahuje.
> Balíčky NuGet (xUnit) potřebuje jen testovací projekt `UcimeCSharp.Testy` – viz bod 8.

## 3. Jak se učit
1. Lekci projdi klávesou **P** (postupně: teorie → ukázky → kvíz → cvičení).
2. U ukázky zmáčkni **Enter** a krokuj šipkami → / ←. Sleduj, jak se mění proměnné.
3. Cvičení: otevři soubor ze složky `Cviceni` (např. `Cv01_Promenne.cs`), smaž `throw new NotImplementedException();`
   a napiš řešení. Ulož, spusť znovu (F5) a dej v lekci **K** (nebo hlavní menu → **4**).
4. Nefunguje to? Dej breakpoint (**F9**) do své metody, v menu kontrol zapni **D** a spusť přes **F5**.
   Debugger se zastaví a **F11** tě pošle do tvé metody.
5. Každý den si dej **3) Opakování** – kvízové otázky se vracejí podle toho, jak je umíš.

## 4. Okenní aplikace (WinForms)
- Pravým na `UcimeCSharp.Gui` → **Set as Startup Project** → F5. Otevře se rozcestník s ukázkami G01–G07.
- Dvojklikem na formulář v Solution Exploreru (např. `Formulare/G01_PozdravForm.cs`) se otevře **designer**.
  Komponenty přidáváš z **Toolboxu** (Ctrl+Alt+X), vlastnosti nastavuješ v okně **Properties** (F4),
  události na ikoně ⚡ v Properties.
- **Tvoje cvičení**: `Formulare/CvicnyForm.cs` – BMI kalkulačka, kterou dokončíš sám (zadání je přímo v souboru, navazuje na lekci 14).

## 5. Unit testy
- **Test → Test Explorer** (Ctrl+E, T) → **Run All**. Testy jsou v projektu `UcimeCSharp.Testy`.
- `MojeTesty.cs` je cvičení k lekci 18: testy jsou zatím přeskočené (`Skip = …`). Odstraň `Skip`, dopiš test podle zadání a spusť ho.

## 6. Kontrola vzorových řešení (pro zvědavé)
- Nahoře v liště přepni konfiguraci z **Debug** na **Reseni** a dej F5 → kontroly poběží proti složce `Reseni`.
  Nezapomeň pak přepnout zpět na **Debug**!
- Z příkazové řádky (ve složce `UcimeCSharp`):
  ```
  dotnet run -- kontrola          (všechna cvičení)
  dotnet run -- kontrola 3        (jen cvičení 3)
  dotnet run -- overit-lekce      (kontrola formátu lekcí)
  dotnet run -c Reseni -- kontrola
  ```

## 7. Kde je uložený postup
`%APPDATA%\UcimeCSharp\postup.json` – smazáním začneš od nuly (cesta je i ve Statistikách).

## 8. Firemní síť a proxy (chyba NU1301 / 407)
Chyba `NU1301 … proxy … 407` znamená, že NuGet se nedostal přes firemní proxy, protože ta vyžaduje přihlášení.
Týká se jen projektu s testy (`UcimeCSharp.Testy`). Zbytek se sestaví i tak.
Pokud se ti tyhle chyby zobrazují při sestavení celé solution, klidně je zatím ignoruj, nebo projekt Testy
dočasně vyřaď (pravým na něj → **Unload Project**).

Jak NuGetu proxy nastavit:
1. **Nejlepší cesta:** zeptej se IT. Firmy mívají vlastní interní zdroj NuGet balíčků nebo povolenou výjimku pro `api.nuget.org`.
   Interní zdroj přidáš ve VS: Tools → Options → NuGet Package Manager → **Package Sources**.
2. **Proxy s přihlášením:** otevři soubor `%AppData%\NuGet\NuGet.Config` (vložíš do adresního řádku Průzkumníka) a do `<configuration>` přidej:
   ```xml
   <config>
     <add key="http_proxy" value="http://adresa-proxy:port" />
     <add key="http_proxy.user" value="DOMENA\uzivatel" />
     <add key="http_proxy.password" value="heslo" />
   </config>
   ```
   Adresu proxy najdeš v chybové hlášce. ⚠ Heslo je v souboru jako čitelný text – ověř si, jestli to firemní pravidla dovolují.
   Bezpečněji ho uloží zašifrované `nuget.exe config -set http_proxy.password=…`, pokud máš `nuget.exe` k dispozici.
3. Potom ve VS: pravým na solution → **Restore NuGet Packages**, nebo v terminálu `dotnet restore`.
