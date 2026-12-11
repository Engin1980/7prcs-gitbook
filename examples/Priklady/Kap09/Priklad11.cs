// Ukázka z kapitoly „Datový typ DateTime“, oddíl „DateTimeOffset“
// Zdroj: datove-typy/datetime/datetime-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad11;

public static class Priklad
{
    public const string Popis = "DateTimeOffset (datetime-rozsireni.md)";

    public static async Task Spustit()
    {
        var t = new DateTimeOffset(2025, 3, 14, 9, 0, 0, TimeSpan.FromHours(1));

        Console.WriteLine(t);                  // 14.03.2025 9:00:00 +01:00
        Console.WriteLine(t.UtcDateTime);      // 14.03.2025 8:00:00
        Console.WriteLine(t.Offset);           // 01:00:00

        var ted = DateTimeOffset.Now;
    }
}
