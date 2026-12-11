// Ukázka z kapitoly „Datový typ String“, oddíl „Formátovací řetězce“
// Zdroj: datove-typy/string/string-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad17;

public static class Priklad
{
    public const string Popis = "Formátovací řetězce (string-rozsireni.md)";

    public static async Task Spustit()
    {
        double x = 1234.5;
        Console.WriteLine(x.ToString("C"));          // 1 234,50 Kč (v české kultuře)
        Console.WriteLine(x.ToString("0000.00"));    // 1234,50
        Console.WriteLine(x.ToString("#,##0.0"));    // 1 234,5
        Console.WriteLine(42.ToString("D5"));        // 00042
        Console.WriteLine(string.Format("{0} + {1} = {2}", 1, 2, 3));   // 1 + 2 = 3
    }
}
