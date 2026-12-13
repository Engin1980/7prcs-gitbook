// Ukázka z kapitoly „Datový typ DateTime“, oddíl „Datový typ TimeSpan“
// Zdroj: datove-typy/datetime/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad05;

public static class Priklad
{
    public const string Popis = "Datový typ TimeSpan (README.md)";

    public static async Task Spustit()
    {
        var start = new DateTime(2025, 3, 14, 8, 0, 0);
        var end = new DateTime(2025, 3, 15, 10, 30, 0);

        TimeSpan difference = end - start;
        Console.WriteLine(difference);                  // 1.02:30:00
        Console.WriteLine(difference.Hours);            // 2, pouze složka hodin
        Console.WriteLine(difference.TotalHours);       // 26,5, celkový počet hodin

        DateTime later = start + TimeSpan.FromMinutes(90);   // 9:30
    }
}
