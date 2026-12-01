"""
G05 – Galerie komponent: "která komponenta co dělá". Každá záložka ukazuje skupinu widgetů.
Klikni na libovolnou komponentu a vpravo uvidíš její VLASTNOSTI (jako okno Properties / PropertyGrid ve VS).
"""
import tkinter as tk
from tkinter import colorchooser, filedialog, messagebox, simpledialog, ttk

try:
    from gui.zaklad import spust_samostatne
except ModuleNotFoundError:
    import sys, pathlib; sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1]))  # noqa: E401
    from gui.zaklad import spust_samostatne


class Okno(tk.Toplevel):
    def __init__(self, rodic):
        super().__init__(rodic)
        self.title("G05 – Galerie komponent")
        self.geometry("900x560")
        hlavni = ttk.PanedWindow(self, orient="horizontal")
        hlavni.pack(fill="both", expand=True)

        self.zalozky = ttk.Notebook(hlavni)
        hlavni.add(self.zalozky, weight=3)

        prava = ttk.Frame(hlavni, padding=6)
        hlavni.add(prava, weight=2)
        self.popis = ttk.Label(prava, text="Klikni na komponentu vlevo.", wraplength=320, justify="left")
        self.popis.pack(fill="x", pady=(0, 6))
        self.vlastnosti = ttk.Treeview(prava, columns=("hodnota",), height=18)
        self.vlastnosti.heading("#0", text="Vlastnost")
        self.vlastnosti.heading("hodnota", text="Hodnota")
        self.vlastnosti.column("#0", width=140)
        self.vlastnosti.pack(fill="both", expand=True)

        self._zalozka_zakladni()
        self._zalozka_vyber()
        self._zalozka_seznamy()
        self._zalozka_dialogy()
        self._zalozka_kresleni()

    # --- pomocníci -------------------------------------------------------------
    def _ukaz(self, widget, popis):
        """Zaregistruje widget: kliknutí na něj ukáže jeho popis a vlastnosti."""
        def zobraz(_=None):
            self.popis.config(text=f"{type(widget).__module__.split('.')[-1]}.{type(widget).__name__}\n\n{popis}")
            self.vlastnosti.delete(*self.vlastnosti.get_children())
            for klic in sorted(widget.keys()):
                try:
                    hodnota = widget.cget(klic)
                except tk.TclError:
                    continue
                self.vlastnosti.insert("", "end", text=klic, values=(str(hodnota),))
        widget.bind("<Button-1>", zobraz, add="+")
        widget.bind("<FocusIn>", zobraz, add="+")
        return widget

    def _novy_list(self, nazev):
        ramec = ttk.Frame(self.zalozky, padding=10)
        self.zalozky.add(ramec, text=nazev)
        ramec.columnconfigure(1, weight=1)
        return ramec

    def _radek(self, ramec, radek, popisek, widget, popis):
        ttk.Label(ramec, text=popisek).grid(row=radek, column=0, sticky="nw", padx=(0, 8), pady=4)
        widget.grid(row=radek, column=1, sticky="ew", pady=4)
        self._ukaz(widget, popis)

    # --- záložky -------------------------------------------------------------------
    def _zalozka_zakladni(self):
        r = self._novy_list("Základní")
        self._radek(r, 0, "Label", ttk.Label(r, text="Jen zobrazuje text nebo obrázek."),
                    "Popisek. Uživatel ho nemění. text=, image=, foreground=. (WinForms: Label)")
        self._radek(r, 1, "Entry", ttk.Entry(r),
                    "Jednořádkový vstup. Čtení: .get(), zápis: .delete(0, 'end') + .insert(0, text). "
                    "Pro heslo show='*'. (WinForms: TextBox)")
        self._radek(r, 2, "Button", ttk.Button(r, text="Klikni", command=lambda: messagebox.showinfo("Button", "Kliknuto!", parent=self)),
                    "Tlačítko. Akce v command=funkce (bez závorek). (WinForms: Button + Click)")
        text = tk.Text(r, height=4)
        text.insert("1.0", "Víceřádkový text.\nČtení: .get('1.0', 'end-1c')")
        self._radek(r, 3, "Text", text, "Víceřádkový editor, umí i barvy (tagy). (WinForms: TextBox Multiline / RichTextBox)")
        self._radek(r, 4, "Spinbox", ttk.Spinbox(r, from_=0, to=100),
                    "Číslo s šipkami nahoru/dolů. from_, to, increment. (WinForms: NumericUpDown)")
        self._radek(r, 5, "Scale", ttk.Scale(r, from_=0, to=100),
                    "Posuvník pro výběr hodnoty z rozsahu. (WinForms: TrackBar)")
        prubeh = ttk.Progressbar(r, maximum=100, value=65)
        self._radek(r, 6, "Progressbar", prubeh,
                    "Ukazatel průběhu. value=, maximum=, mode='indeterminate' pro neznámou délku. (WinForms: ProgressBar)")

    def _zalozka_vyber(self):
        r = self._novy_list("Výběr")
        self._radek(r, 0, "Checkbutton", ttk.Checkbutton(r, text="Souhlasím", variable=tk.BooleanVar(value=True)),
                    "Ano/ne. Hodnota v BooleanVar. (WinForms: CheckBox)")
        volba = tk.StringVar(value="kava")
        skupina = ttk.Frame(r)
        for hodnota, popisek in [("kava", "Káva"), ("caj", "Čaj"), ("voda", "Voda")]:
            self._ukaz(ttk.Radiobutton(skupina, text=popisek, value=hodnota, variable=volba),
                       "Jedna z několika možností – všechny sdílí jednu proměnnou. (WinForms: RadioButton)").pack(side="left")
        self._radek(r, 1, "Radiobutton", skupina, "Frame se skupinou Radiobuttonů.")
        self._radek(r, 2, "Combobox", ttk.Combobox(r, values=["Praha", "Brno", "Ostrava"], state="readonly"),
                    "Rozbalovací výběr. state='readonly' = jen z nabídky. Událost <<ComboboxSelected>>. (WinForms: ComboBox)")
        self._radek(r, 3, "LabelFrame", ttk.LabelFrame(r, text="Skupina", height=60),
                    "Rámeček s nadpisem, seskupuje komponenty. (WinForms: GroupBox)")

    def _zalozka_seznamy(self):
        r = self._novy_list("Seznamy a tabulky")
        seznam = tk.Listbox(r, height=5)
        for x in ["jablko", "hruška", "švestka", "meruňka"]:
            seznam.insert("end", x)
        self._radek(r, 0, "Listbox", seznam, "Jednoduchý seznam. .curselection() = vybrané indexy. (WinForms: ListBox)")
        tabulka = ttk.Treeview(r, columns=("cena", "skladem"), height=4)
        tabulka.heading("#0", text="Název")
        tabulka.heading("cena", text="Cena")
        tabulka.heading("skladem", text="Skladem")
        ovoce = tabulka.insert("", "end", text="Ovoce", open=True)
        tabulka.insert(ovoce, "end", text="Jablko", values=("4,90", 120))
        tabulka.insert(ovoce, "end", text="Banán", values=("6,50", 80))
        tabulka.insert("", "end", text="Rohlík", values=("3,50", 200))
        self._radek(r, 1, "Treeview", tabulka,
                    "Tabulka i strom zároveň. columns=, heading(), insert(rodic, 'end', values=…). "
                    "(WinForms: DataGridView / ListView / TreeView)")

    def _zalozka_dialogy(self):
        r = self._novy_list("Dialogy")
        vysledek = ttk.Label(r, text="")
        vysledek.grid(row=10, column=0, columnspan=2, sticky="w", pady=10)
        akce = [
            ("messagebox.showinfo", lambda: messagebox.showinfo("Info", "Informace", parent=self)),
            ("messagebox.askyesno", lambda: vysledek.config(text=f"Odpověď: {messagebox.askyesno('Otázka', 'Líbí se ti Python?', parent=self)}")),
            ("filedialog.askopenfilename", lambda: vysledek.config(text=f"Soubor: {filedialog.askopenfilename(parent=self) or '(storno)'}")),
            ("filedialog.askdirectory", lambda: vysledek.config(text=f"Složka: {filedialog.askdirectory(parent=self) or '(storno)'}")),
            ("colorchooser.askcolor", lambda: vysledek.config(text=f"Barva: {colorchooser.askcolor(parent=self)[1]}")),
            ("simpledialog.askstring", lambda: vysledek.config(text=f"Text: {simpledialog.askstring('Dotaz', 'Jak se jmenuješ?', parent=self)}")),
        ]
        for i, (nazev, funkce) in enumerate(akce):
            self._radek(r, i, nazev, ttk.Button(r, text="Zkusit", command=funkce),
                        f"{nazev}() – hotové dialogové okno. Vrací výsledek, při Storno prázdnou hodnotu / None.")

    def _zalozka_kresleni(self):
        r = self._novy_list("Kreslení (Canvas)")
        platno = tk.Canvas(r, width=400, height=260, background="white")
        platno.create_rectangle(20, 20, 120, 90, fill="#5dade2", outline="")
        platno.create_oval(150, 20, 240, 110, fill="#f5b041", outline="")
        platno.create_line(20, 150, 380, 150, width=3, fill="#2c3e50", arrow="last")
        platno.create_text(200, 200, text="Táhni myší a kresli", font=("Segoe UI", 12))
        platno.bind("<B1-Motion>", lambda e: platno.create_oval(e.x - 3, e.y - 3, e.x + 3, e.y + 3, fill="#8e44ad", outline=""))
        self._radek(r, 0, "Canvas", platno,
                    "Plátno na kreslení: create_line/rectangle/oval/text/image. Grafy, hry, diagramy. (WinForms: Panel + Paint)")


if __name__ == "__main__":
    spust_samostatne(Okno)
