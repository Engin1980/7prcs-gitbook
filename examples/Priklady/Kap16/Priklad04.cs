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
        static void ProvedNaVsech(int[] cisla, Func<int, int> operace)
        {
            foreach (int c in cisla)
            {
                Console.WriteLine(operace(c));
            }
        }

        static int Ctverec(int x) => x * x;

        ProvedNaVsech(new[] { 1, 2, 3 }, Ctverec);          // 1, 4, 9
        ProvedNaVsech(new[] { 1, 2, 3 }, x => x + 100);     // 101, 102, 103
    }
}
