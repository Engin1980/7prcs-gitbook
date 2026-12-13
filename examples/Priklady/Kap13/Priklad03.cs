// Ukázka z kapitoly „Výjimky“, oddíl „Zpracování výjimek“
// Zdroj: techniky/vyjimky/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad03;

public static class Priklad
{
    public const string Popis = "Zpracování výjimek (README.md)";

    public static async Task Spustit()
    {
        static void Process() => throw new IOException("Soubor nelze zpracovat.");

        // špatně: chyba zmizí beze stopy
        try { Process(); }
        catch (Exception) { }

        // lépe: zachytíme konkrétní chybu a reagujeme na ni
        try { Process(); }
        catch (IOException ex)
        {
            Console.WriteLine($"Chyba při práci se souborem: {ex.Message}");
        }
    }
}
