// Ukázka z kapitoly „Datový typ DateTime“, oddíl „DateTimeKind“
// Zdroj: datove-typy/datetime/datetime-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad09;

public static class Priklad
{
    public const string Popis = "DateTimeKind (datetime-rozsireni.md)";

    public static async Task Spustit()
    {
        var a = new DateTime(2025, 3, 14, 9, 0, 0);
        var b = new DateTime(2025, 3, 14, 9, 0, 0, DateTimeKind.Utc);

        Console.WriteLine(a.Kind);                 // Unspecified
        Console.WriteLine(b.Kind);                 // Utc
        Console.WriteLine(DateTime.Now.Kind);      // Local
    }
}
