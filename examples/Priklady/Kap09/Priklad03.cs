// Ukázka z kapitoly „Datový typ DateTime“, oddíl „Základní operace s datem a časem“
// Zdroj: datove-typy/datetime/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad03;

public static class Priklad
{
    public const string Popis = "Základní operace s datem a časem (README.md)";

    public static async Task Spustit()
    {
        var a = new DateTime(2025, 3, 14, 9, 0, 0);
        var b = new DateTime(2025, 3, 14, 17, 30, 0);

        Console.WriteLine(a < b);                 // True
        Console.WriteLine(a.Date == b.Date);      // True, stejný den
        Console.WriteLine(a == b);                // False
    }
}
