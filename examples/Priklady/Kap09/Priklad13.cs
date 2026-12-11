// Ukázka z kapitoly „Datový typ DateTime“, oddíl „Časové posuny a letní čas“
// Zdroj: datove-typy/datetime/datetime-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad13;

public static class Priklad
{
    public const string Popis = "Časové posuny a letní čas (datetime-rozsireni.md)";

    public static async Task Spustit()
    {
        var praha = TimeZoneInfo.FindSystemTimeZoneById("Europe/Prague");
        var neexistujici = new DateTime(2025, 3, 30, 2, 30, 0);   // hodina při přechodu vynechána

        Console.WriteLine(praha.IsInvalidTime(neexistujici));     // True
    }
}
