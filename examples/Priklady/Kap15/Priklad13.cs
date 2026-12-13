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
        var students = Data.Students();   // data z úvodu do LINQ

        var best = students
            .Where(s => s.Age == 20)
            .OrderBy(s => s.Average)
            .Select(s => s.Name)
            .ToList();

        Console.WriteLine(string.Join(", ", best));   // Anna, Eva
    }
}
