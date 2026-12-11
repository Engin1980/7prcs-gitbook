// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Základní operace LINQ“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad13;

public static class Priklad
{
    public const string Popis = "Základní operace LINQ (README.md)";

    public static async Task Spustit()
    {
        var studenti = Data.Studenti();   // data z úvodu do LINQ

        var nejlepsi = studenti
            .Where(s => s.Vek == 20)
            .OrderBy(s => s.Prumer)
            .Select(s => s.Jmeno)
            .ToList();

        Console.WriteLine(string.Join(", ", nejlepsi));   // Anna, Eva
    }
}
