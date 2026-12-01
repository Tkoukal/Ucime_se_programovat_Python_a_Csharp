"""Projekt 8 – Průzkumník složek. Procvičí: pathlib, os, rekurze, výjimky (PermissionError), datum."""
import os
import string
import subprocess
import sys
from datetime import datetime, timedelta
from pathlib import Path


def velikost_text(bajtu: float) -> str:
    for jednotka in ("B", "kB", "MB", "GB"):
        if bajtu < 1024:
            return f"{bajtu:.0f} {jednotka}" if jednotka == "B" else f"{bajtu:.1f} {jednotka}"
        bajtu /= 1024
    return f"{bajtu:.1f} TB"


def velikost_slozky(slozka: Path) -> int:
    celkem = 0
    for p in slozka.rglob("*"):
        try:
            if p.is_file():
                celkem += p.stat().st_size
        except (PermissionError, OSError):
            pass                       # systémové soubory, ke kterým nemáme přístup
    return celkem


def vypis(slozka: Path) -> list[Path]:
    try:
        polozky = sorted(slozka.iterdir(), key=lambda p: (not p.is_dir(), p.name.lower()))
    except PermissionError:
        print("Do této složky nemáš přístup.")
        return []
    for i, p in enumerate(polozky, start=1):
        try:
            st = p.stat()
            zmena = datetime.fromtimestamp(st.st_mtime)
            info = "<SLOŽKA>" if p.is_dir() else velikost_text(st.st_size)
            print(f" {i:3}) {p.name[:40]:<40} {info:>10}  {zmena:%d.%m.%Y %H:%M}")
        except OSError:
            print(f" {i:3}) {p.name[:40]:<40} {'?':>10}")
    return polozky


def otevri(cesta: Path) -> None:
    if os.name == "nt":
        os.startfile(cesta)                        # výchozí program Windows
    else:
        subprocess.Popen(["xdg-open" if sys.platform != "darwin" else "open", str(cesta)])


def disky() -> None:
    import shutil
    for pismeno in string.ascii_uppercase if os.name == "nt" else []:
        disk = Path(f"{pismeno}:/")
        if disk.exists():
            c, _, volno = shutil.disk_usage(disk)
            print(f"  {pismeno}:  volno {velikost_text(volno):>9} z {velikost_text(c)}")
    if os.name != "nt":
        import shutil as sh
        c, _, volno = sh.disk_usage("/")
        print(f"  /  volno {velikost_text(volno)} z {velikost_text(c)}")


def main() -> None:
    slozka = Path.home()
    while True:
        print(f"\n=== PRŮZKUMNÍK ===  {slozka}")
        polozky = vypis(slozka)
        print("\n číslo = otevřít   ..) nahoru   c) jít na cestu   v) velikost složky   n) 10 největších")
        print(" s) soubory starší než N dní   d) disky   0) konec")
        volba = input("> ").strip().lower()
        if volba in ("0", "q"):
            return
        if volba == "..":
            slozka = slozka.parent
        elif volba == "c":
            nova = Path(input("Cesta: ").strip().strip('"')).expanduser()
            if nova.is_dir():
                slozka = nova
            else:
                print("Taková složka neexistuje.")
        elif volba == "v":
            print(f"Velikost včetně podsložek: {velikost_text(velikost_slozky(slozka))}")
        elif volba == "n":
            soubory = []
            for p in slozka.rglob("*"):
                try:
                    if p.is_file():
                        soubory.append((p.stat().st_size, p))
                except OSError:
                    pass
            for vel, p in sorted(soubory, reverse=True)[:10]:
                print(f"  {velikost_text(vel):>10}  {p.relative_to(slozka)}")
        elif volba == "s":
            dni = input("Kolik dní? ").strip()
            if dni.isdigit():
                hranice = datetime.now() - timedelta(days=int(dni))
                for p in slozka.iterdir():
                    if p.is_file() and datetime.fromtimestamp(p.stat().st_mtime) < hranice:
                        print(f"  {p.name}")
        elif volba == "d":
            disky()
        elif volba.isdigit() and 1 <= int(volba) <= len(polozky):
            cil = polozky[int(volba) - 1]
            if cil.is_dir():
                slozka = cil
            else:
                otevri(cil)


if __name__ == "__main__":
    main()
