// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Generická metoda“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad27;

public static class Priklad
{
    public const string Popis = "Generická metoda";

    public static async Task Spustit()
    {
        static void Swap<T>(ref T a, ref T b)
        {
            (a, b) = (b, a);
        }

        int x = 1, y = 2;
        Swap(ref x, ref y);                    // T je odvozeno jako int
        Console.WriteLine($"{x}, {y}");         // 2, 1

        string s1 = "první", s2 = "druhý";
        Swap<string>(ref s1, ref s2);          // typ lze uvést i výslovně
    }
}
