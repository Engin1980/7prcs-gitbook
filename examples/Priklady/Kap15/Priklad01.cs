// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Pole (Array)“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad01;

public static class Priklad
{
    public const string Popis = "Pole (Array) (README.md)";

    public static async Task Spustit()
    {
        int[] teploty = new int[5];                  // pět nul
        int[] cisla = { 3, 1, 4, 1, 5 };             // inicializace hodnotami

        cisla[0] = 10;
        Console.WriteLine(cisla.Length);             // 5
        Console.WriteLine(cisla[^1]);                // 5, poslední prvek

        Array.Sort(cisla);
        Console.WriteLine(string.Join(",", cisla));  // 1,1,4,5,10
        // cisla[5] = 0;   // IndexOutOfRangeException
    }
}
