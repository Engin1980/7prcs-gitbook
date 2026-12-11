// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Inicializace kolekcí a collection expressions“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad17;

public static class Priklad
{
    public const string Popis = "Inicializace kolekcí a collection expressions (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        int[] a = [1, 2, 3];
        List<int> b = [4, 5];
        List<int> spojene = [..a, ..b, 6];     // 1, 2, 3, 4, 5, 6

        Console.WriteLine(string.Join(",", spojene));
    }
}
