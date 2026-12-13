// Ukázka z kapitoly „Datový typ DateTime“, oddíl „Časová pásma“
// Zdroj: datove-typy/datetime/datetime-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad12;

public static class Priklad
{
    public const string Popis = "Časová pásma (datetime-rozsireni.md)";

    public static async Task Spustit()
    {
        var utc = new DateTime(2025, 7, 1, 12, 0, 0, DateTimeKind.Utc);

        TimeZoneInfo prague = TimeZoneInfo.FindSystemTimeZoneById("Europe/Prague");
        DateTime inPrague = TimeZoneInfo.ConvertTimeFromUtc(utc, prague);
        Console.WriteLine(inPrague);   // 1.7.2025 14:00:00 (letní čas, UTC+2)
    }
}
