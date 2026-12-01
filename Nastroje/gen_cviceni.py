"""
Vygeneruje zadání cvičení ze vzorových řešení: blok mezi značkami
    // ▼ řešení   …   // ▲        (C#, JavaScript)
    # ▼ řešení    …   # ▲         (Python)
nahradí řádkem "TODO" a uloží do složky cvičení. Cvičení 8 (hledání chyb) se píše ručně, proto se přeskakuje.

Použití:
    python Nastroje/gen_cviceni.py CSharp/UcimeCSharp/Reseni CSharp/UcimeCSharp/Cviceni cs
    python Nastroje/gen_cviceni.py Python/UcimePython/reseni Python/UcimePython/cviceni py
    python Nastroje/gen_cviceni.py JavaScript/UcimeJS/reseni JavaScript/UcimeJS/cviceni js   (budoucí jazyk)

POZOR: přepíše soubory v cílové složce – i to, co už v nich máš napsané! Používá se jen při tvorbě kurzu.
"""
import pathlib
import sys

JAZYKY = {
    # přípona, značka začátku, značka konce, náhradní řádek, prefix ručně psaného cvičení
    "cs": (".cs", "// ▼ řešení", "// ▲", "throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód", "Cv08"),
    "py": (".py", "# ▼ řešení", "# ▲", "raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód", "cv08"),
    "js": (".js", "// ▼ řešení", "// ▲", 'throw new Error("Neimplementováno"); // TODO: smaž tento řádek a napiš svůj kód', "cv08"),
}

src, dst, jazyk = pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2]), sys.argv[3]
pripona, zacatek, konec, nahrada, rucni = JAZYKY[jazyk]
for f in sorted(src.iterdir()):
    if f.suffix != pripona or f.name.startswith(rucni) or f.name.startswith("__"):
        continue
    vystup, preskakuj = [], False
    for radek in f.read_text(encoding="utf-8").splitlines():
        s = radek.strip()
        if s == zacatek:
            odsazeni = radek[:len(radek) - len(radek.lstrip())]
            vystup.append(odsazeni + nahrada)
            preskakuj = True
        elif s == konec:
            preskakuj = False
        elif not preskakuj:
            vystup.append(radek)
    text = "\n".join(vystup) + "\n"
    if jazyk == "cs":
        text = text.replace("namespace UcimeCSharp.Reseni;", "namespace UcimeCSharp.Cviceni;")
    (dst / f.name).write_text(text, encoding="utf-8")
    print("vygenerováno:", f.name)
