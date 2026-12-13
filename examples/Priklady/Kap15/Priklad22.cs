// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Deferred execution“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad22;

public static class Priklad
{
    public const string Popis = "Deferred execution (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        var numbers = new List<int> { 1, 2, 3 };
        var greater = numbers.Where(c => c > 1);     // zatím se nic nevyhodnotilo

        numbers.Add(10);                           // změníme zdroj
        Console.WriteLine(string.Join(",", greater));   // 2,3,10, dotaz se vyhodnotil až teď
    }
}
