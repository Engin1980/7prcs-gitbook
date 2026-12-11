// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „In, out a ref parametry, Params collections“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad15;

public static class Priklad
{
    public const string Popis = "In, out a ref parametry, Params collections (README.md)";

    public static async Task Spustit()
    {
        static int Soucet(params int[] cisla) => cisla.Sum();
        Console.WriteLine(Soucet(1, 2, 3, 4));   // 10
        Console.WriteLine(Soucet());             // 0
    }
}
