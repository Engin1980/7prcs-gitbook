// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Any, All a Contains“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad22;

public static class Priklad
{
    public const string Popis = "Any, All a Contains (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        var studenti = Data.Studenti();   // data z úvodu do LINQ

        Console.WriteLine(studenti.Any(s => s.Prumer < 1.2));    // True
        Console.WriteLine(studenti.All(s => s.Vek >= 20));       // True
        Console.WriteLine(studenti.Any());                       // True, kolekce není prázdná
    }
}
