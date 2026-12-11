// Ukázka z kapitoly „Datové typy v C#“, oddíl „Číselné datové typy“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad03;

public static class Priklad
{
    public const string Popis = "Číselné datové typy (README.md)";

    public static async Task Spustit()
    {
        double d = 0.1 + 0.2;
        Console.WriteLine(d == 0.3);        // False, binární reprezentace je přibližná

        decimal m = 0.1m + 0.2m;
        Console.WriteLine(m == 0.3m);       // True

        Console.WriteLine(int.MaxValue);    // 2147483647
    }
}
