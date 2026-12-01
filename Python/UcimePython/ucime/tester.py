"""
Malý testovací framework pro kontrolu cvičení.
V praxi se používá pytest nebo unittest (lekce 18) – princip je stejný.
"""
import contextlib
import io
import math
import sys
import threading
import traceback

from . import konzole as k

LIMIT_S = 3.0


def bezi_debugger() -> bool:
    return "debugpy" in sys.modules or "pydevd" in sys.modules or sys.gettrace() is not None


class Tester:
    def __init__(self, zastavit_v_debuggeru: bool = False, tichy: bool = False):
        self.uspesne = self.neuspesne = self.nevyreseno = 0
        self.zastavit_v_debuggeru = zastavit_v_debuggeru
        self.tichy = tichy

    @property
    def celkem(self) -> int:
        return self.uspesne + self.neuspesne + self.nevyreseno

    # ---- veřejné kontroly -------------------------------------------------
    def over(self, popis: str, funkce, ocekavano) -> None:
        def test():
            vysledek = funkce()
            if _rovna(vysledek, ocekavano):
                return None
            return f"očekáváno {zobraz(ocekavano)}, ale vrátilo se {zobraz(vysledek)}"
        self._spust(popis, test)

    def over_plati(self, popis: str, podminka, co_se_ocekava: str = "podmínka měla platit") -> None:
        self._spust(popis, lambda: None if podminka() else co_se_ocekava)

    def over_vyjimku(self, popis: str, typ, funkce) -> None:
        def test():
            try:
                funkce()
            except NotImplementedError:
                raise
            except typ:
                return None
            except Exception as ex:
                return f"očekávala se výjimka {typ.__name__}, ale přišla {type(ex).__name__}: {ex}"
            return f"očekávala se výjimka {typ.__name__}, ale žádná nenastala"
        self._spust(popis, test)

    def over_vystup(self, popis: str, funkce, ocekavany: str) -> None:
        def test():
            buf = io.StringIO()
            with contextlib.redirect_stdout(buf):
                funkce()
            skutecny = buf.getvalue().rstrip("\n")
            if skutecny == ocekavany.rstrip("\n"):
                return None
            return f"výstup se liší.\n         očekáváno: {zobraz(ocekavany)}\n         vypsáno:   {zobraz(skutecny)}"
        self._spust(popis, test)

    # ---- spouštění ----------------------------------------------------------
    def _spust(self, popis: str, test) -> None:
        vysledek = {"chyba": None, "vyjimka": None}

        def beh():
            try:
                if self.zastavit_v_debuggeru and bezi_debugger():
                    # ▼▼▼ Debugger se zastavil tady. Stiskni F11 (Step Into) a dostaneš se do své funkce. ▼▼▼
                    breakpoint()
                vysledek["chyba"] = test()
            except BaseException as ex:   # noqa: BLE001 – chceme zachytit opravdu vše
                vysledek["vyjimka"] = ex

        vlakno = threading.Thread(target=beh, daemon=True)
        vlakno.start()
        vlakno.join(None if self.zastavit_v_debuggeru else LIMIT_S)

        if vlakno.is_alive():
            self.neuspesne += 1
            self._vypis("⏱", popis, "cervena",
                        f"test běžel déle než {LIMIT_S:.0f} s – nemáš tam nekonečný cyklus?")
            return
        ex = vysledek["vyjimka"]
        if isinstance(ex, NotImplementedError):
            self.nevyreseno += 1
            self._vypis("○", popis, "tmavoseda", "ještě není napsáno (raise NotImplementedError)")
        elif ex is not None:
            self.neuspesne += 1
            self._vypis("✘", popis, "cervena", f"spadlo na výjimce {type(ex).__name__}: {ex}{_misto_chyby(ex)}")
        elif vysledek["chyba"] is not None:
            self.neuspesne += 1
            self._vypis("✘", popis, "cervena", vysledek["chyba"])
        else:
            self.uspesne += 1
            self._vypis("✔", popis, "zelena", None)

    def _vypis(self, znak, popis, barva, detail) -> None:
        if self.tichy and barva == "zelena":
            return
        print(k.barva(f"  {znak} ", barva) + k.barva(popis, "seda" if barva == "zelena" else "bila"))
        if detail:
            k.radek("       " + detail, "tmavoseda" if barva == "tmavoseda" else "zluta")


def _misto_chyby(ex: BaseException) -> str:
    for ramec in reversed(traceback.extract_tb(ex.__traceback__)):
        if "cviceni" in ramec.filename or "reseni" in ramec.filename:
            soubor = ramec.filename.replace("\\", "/").split("/")[-1]
            return (f"\n         ↳ v {soubor}, řádek {ramec.lineno} (funkce {ramec.name}) – "
                    f"dej tam breakpoint (F9) a spusť znovu (F5)")
    return ""


def _rovna(a, b) -> bool:
    if isinstance(a, float) or isinstance(b, float):
        try:
            return math.isclose(a, b, rel_tol=1e-9, abs_tol=1e-9)
        except TypeError:
            return False
    return a == b and type(a) is type(b) if isinstance(b, bool) else a == b


def zobraz(h) -> str:
    if isinstance(h, str):
        return '"' + h.replace("\n", "\\n") + '"'
    return repr(h)
