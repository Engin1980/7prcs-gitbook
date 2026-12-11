// Ukázka z kapitoly „Datový typ DateTime“, oddíl „TryParse a TryParseExact“
// Zdroj: datove-typy/datetime/datetime-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad14;

public static class Priklad
{
    public const string Popis = "TryParse a TryParseExact (datetime-rozsireni.md)";

    public static async Task Spustit()
    {
        string text = "2025-03-14 09:30";

        bool ok = DateTime.TryParseExact(
            text,
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime vysledek);

        Console.WriteLine(ok);                              // True
        Console.WriteLine(vysledek.ToString("d.M.yyyy"));   // 14.3.2025
    }
}
