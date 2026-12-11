// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „GroupBy a Join“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad20;

public static class Priklad
{
    public const string Popis = "GroupBy a Join (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        var studenti = Data.Studenti();   // data z úvodu do LINQ

        var podleVeku = studenti.GroupBy(s => s.Vek);
        foreach (var skupina in podleVeku)
        {
            Console.WriteLine($"{skupina.Key}: {string.Join(", ", skupina.Select(s => s.Jmeno))}");
        }
        // 20: Eva, Anna
        // 22: Jan
        // 21: Petr
    }
}
