// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Distinct a DistinctBy“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad24;

public static class Priklad
{
    public const string Popis = "Distinct a DistinctBy (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        var studenti = Data.Studenti();   // data z úvodu do LINQ

        var cisla2 = new[] { 1, 2, 2, 3, 3, 3 };
        Console.WriteLine(string.Join(",", cisla2.Distinct()));       // 1,2,3

        var jedenZKazdeho = studenti.DistinctBy(s => s.Vek);
        Console.WriteLine(jedenZKazdeho.Count());                     // 3
    }
}
