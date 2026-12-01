namespace UcimeCSharp.Gui;

internal static class Program
{
    /// <summary>
    /// Vstupní bod okenní aplikace. [STAThread] je u WinForms povinný
    /// (schránka, dialogy a drag&drop vyžadují tzv. single-threaded apartment).
    /// </summary>
    [STAThread]
    private static void Main()
    {
        // Nastaví vysoké DPI, výchozí písmo a vizuální styly (generuje se z .csproj).
        ApplicationConfiguration.Initialize();

        // Globální pojistka: neošetřená výjimka v GUI ukáže hlášku místo tichého pádu.
        Application.ThreadException += (s, e) =>
            MessageBox.Show(e.Exception.Message, "Neošetřená chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);

        Application.Run(new HlavniForm());
    }
}
