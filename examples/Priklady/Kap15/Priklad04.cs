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
        var mesta = new HashSet<string> { "Ostrava", "Brno", "Ostrava" };
        Console.WriteLine(mesta.Count);              // 2, duplicita se ignoruje
        Console.WriteLine(mesta.Add("Brno"));        // False, už tam je
        Console.WriteLine(mesta.Contains("Praha"));  // False

        var jina = new HashSet<string> { "Brno", "Praha" };
        mesta.IntersectWith(jina);                   // průnik
        Console.WriteLine(string.Join(",", mesta));  // Brno
    }
}
