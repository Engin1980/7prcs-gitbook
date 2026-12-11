// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Agregační operace“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad14;

public static class Priklad
{
    public const string Popis = "Agregační operace (README.md)";

    public static async Task Spustit()
    {
        var studenti = Data.Studenti();   // data z úvodu do LINQ

        Console.WriteLine(studenti.Count());                        // 4
        Console.WriteLine(studenti.Count(s => s.Vek > 20));         // 2
        Console.WriteLine(studenti.Average(s => s.Prumer));         // 1,55 (přesně 1,5499999999999998, double je přibližný)
        Console.WriteLine(studenti.Max(s => s.Vek));                // 22
        Console.WriteLine(studenti.Sum(s => s.Vek));                // 83
    }
}
