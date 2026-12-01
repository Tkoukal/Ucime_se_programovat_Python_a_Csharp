using System.Diagnostics;

namespace UcimeCSharp.Projekty;

/// <summary>
/// Projekt 8 – Průzkumník složek. Procvičí: DriveInfo, DirectoryInfo, FileInfo, rekurzi,
/// ošetření přístupových práv a spouštění souborů ve Windows.
/// </summary>
public static class P08_Pruzkumnik
{
    public static void Spust()
    {
        var aktualni = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
        while (true)
        {
            Console.WriteLine($"\n📂 {aktualni.FullName}");
            List<FileSystemInfo> polozky;
            try
            {
                polozky = aktualni.GetDirectories().Where(d => !d.Attributes.HasFlag(FileAttributes.Hidden)).OrderBy(d => d.Name).Cast<FileSystemInfo>()
                    .Concat(aktualni.GetFiles().Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden)).OrderBy(f => f.Name))
                    .ToList();
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⛔ Do této složky nemáš přístup. Vracím se o úroveň výš.");
                aktualni = aktualni.Parent ?? aktualni;
                continue;
            }

            for (int i = 0; i < polozky.Count && i < 40; i++)
            {
                var p = polozky[i];
                string info = p is FileInfo f ? Velikost(f.Length) : "<složka>";
                Console.WriteLine($" {i + 1,3}) {(p is DirectoryInfo ? "📁" : "📄")} {p.Name,-40} {info,12}  {p.LastWriteTime:d. M. yyyy}");
            }
            if (polozky.Count > 40) Console.WriteLine($"   … a dalších {polozky.Count - 40} položek");

            Console.WriteLine("\n číslo = otevřít   .. = nahoru   d = disky   v = velikost složky   h = hledat   k = konec");
            Console.Write("> ");
            string volba = (Console.ReadLine() ?? "k").Trim();
            if (volba == "k") return;
            if (volba == ".." && aktualni.Parent != null) aktualni = aktualni.Parent;
            else if (volba == "d") aktualni = VyberDisk() ?? aktualni;
            else if (volba == "v")
            {
                Console.WriteLine("Počítám…");
                var stopky = Stopwatch.StartNew();
                long velikost = VelikostSlozky(aktualni, out int nepristupne);
                Console.WriteLine($"Velikost: {Velikost(velikost)} (za {stopky.ElapsedMilliseconds} ms, nepřístupných složek: {nepristupne})");
            }
            else if (volba == "h")
            {
                Console.Write("Maska (např. *.pdf): ");
                string maska = (Console.ReadLine() ?? "*").Trim();
                var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true };
                foreach (var f in aktualni.EnumerateFiles(maska, options).Take(30))
                    Console.WriteLine($"  {f.FullName}  ({Velikost(f.Length)})");
            }
            else if (int.TryParse(volba, out int n) && n >= 1 && n <= polozky.Count)
            {
                if (polozky[n - 1] is DirectoryInfo d) aktualni = d;
                else Otevri(polozky[n - 1].FullName);
            }
        }
    }

    /// <summary>Rekurze: velikost složky = soubory + velikosti všech podsložek.</summary>
    private static long VelikostSlozky(DirectoryInfo slozka, out int nepristupne)
    {
        nepristupne = 0;
        long soucet = 0;
        try
        {
            foreach (var f in slozka.GetFiles()) soucet += f.Length;
            foreach (var d in slozka.GetDirectories())
            {
                soucet += VelikostSlozky(d, out int n);
                nepristupne += n;
            }
        }
        catch (UnauthorizedAccessException) { nepristupne++; }
        catch (DirectoryNotFoundException) { nepristupne++; }
        return soucet;
    }

    private static DirectoryInfo? VyberDisk()
    {
        var disky = DriveInfo.GetDrives().Where(d => d.IsReady).ToList();
        for (int i = 0; i < disky.Count; i++)
            Console.WriteLine($" {i + 1}) {disky[i].Name,-6} {disky[i].DriveType,-10} volno {Velikost(disky[i].AvailableFreeSpace)} z {Velikost(disky[i].TotalSize)}");
        Console.Write("Disk: ");
        return int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= disky.Count ? disky[n - 1].RootDirectory : null;
    }

    private static void Otevri(string cesta)
    {
        try
        {
            // UseShellExecute = true → Windows otevře soubor výchozí aplikací (jako dvojklik).
            Process.Start(new ProcessStartInfo(cesta) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Soubor nejde otevřít: {ex.Message}");
        }
    }

    public static string Velikost(long bajty)
    {
        string[] jednotky = { "B", "KB", "MB", "GB", "TB" };
        double v = bajty;
        int j = 0;
        while (v >= 1024 && j < jednotky.Length - 1) { v /= 1024; j++; }
        return $"{v:0.#} {jednotky[j]}";
    }
}
