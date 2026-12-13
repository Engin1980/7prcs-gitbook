// Ukázka z kapitoly „Datový typ String“, oddíl „Formátování řetězců“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad11;

public static class Priklad
{
    public const string Popis = "Formátování řetězců (README.md)";

    public static async Task Spustit()
    {
        double price = 1234.5678;
        Console.WriteLine($"{price:F2}");       // 1234,57 (dvě desetinná místa)
        Console.WriteLine($"{price:N0}");       // 1 235 (oddělené tisíce)
        Console.WriteLine($"{0.256:P1}");      // 25,6 % (procenta)
        Console.WriteLine($"[{"Eva",8}]");     // [     Eva] (zarovnání doprava)
        Console.WriteLine($"[{"Eva",-8}]");    // [Eva     ] (zarovnání doleva)
    }
}
