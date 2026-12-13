// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Kolekce HashSet\<T\>“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad04;

public static class Priklad
{
    public const string Popis = "Kolekce HashSet<T> (README.md)";

    public static async Task Spustit()
    {
        var cities = new HashSet<string> { "Ostrava", "Brno", "Ostrava" };
        Console.WriteLine(cities.Count);              // 2, duplicita se ignoruje
        Console.WriteLine(cities.Add("Brno"));        // False, už tam je
        Console.WriteLine(cities.Contains("Praha"));  // False

        var other = new HashSet<string> { "Brno", "Praha" };
        cities.IntersectWith(other);                   // průnik
        Console.WriteLine(string.Join(",", cities));  // Brno
    }
}
