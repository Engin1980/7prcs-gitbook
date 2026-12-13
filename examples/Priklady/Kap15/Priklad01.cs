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
        int[] temperatures = new int[5];                  // pět nul
        int[] numbers = { 3, 1, 4, 1, 5 };             // inicializace hodnotami

        numbers[0] = 10;
        Console.WriteLine(numbers.Length);             // 5
        Console.WriteLine(numbers[^1]);                // 5, poslední prvek

        Array.Sort(numbers);
        Console.WriteLine(string.Join(",", numbers));  // 1,1,4,5,10
        // numbers[5] = 0;   // IndexOutOfRangeException
    }
}
