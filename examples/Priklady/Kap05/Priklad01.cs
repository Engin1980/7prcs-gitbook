// Ukázka z kapitoly „Hodnotové datové typy, struct“, oddíl „Hodnotové datové typy“
// Zdroj: datove-typy/hodnotove-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap05.Priklad01;

public static class Priklad
{
    public const string Popis = "Hodnotové datové typy (README.md)";

    public static async Task Spustit()
    {
        int a = 5;
        int b = a;
        b = 10;
        Console.WriteLine($"{a}, {b}");   // 5, 10
    }
}
