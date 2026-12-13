// Ukázka z kapitoly „Delegáti a události“, oddíl „Předávání metod jako parametrů“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad04;

public static class Priklad
{
    public const string Popis = "Předávání metod jako parametrů (README.md)";

    public static async Task Spustit()
    {
        static void ApplyToAll(int[] numbers, Func<int, int> operation)
        {
            foreach (int c in numbers)
            {
                Console.WriteLine(operation(c));
            }
        }

        static int Square(int x) => x * x;

        ApplyToAll(new[] { 1, 2, 3 }, Square);          // 1, 4, 9
        ApplyToAll(new[] { 1, 2, 3 }, x => x + 100);     // 101, 102, 103
    }
}
