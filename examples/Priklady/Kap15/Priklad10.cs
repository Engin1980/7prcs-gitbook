// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Rozhraní IEnumerable\<T\> a ICollection\<T\>“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad10;

public static class Priklad
{
    public const string Popis = "Rozhraní IEnumerable<T> a ICollection<T> (README.md)";

    public static async Task Spustit()
    {
        static int Sum(IEnumerable<int> numbers)
        {
            int s = 0;
            foreach (int c in numbers) s += c;
            return s;
        }

        Console.WriteLine(Sum(new int[] { 1, 2, 3 }));          // 6
        Console.WriteLine(Sum(new List<int> { 4, 5 }));         // 9
    }
}
