// Ukázka z kapitoly „Datový typ DateTime“, oddíl „Formátování data a času“
// Zdroj: datove-typy/datetime/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad06;

public static class Priklad
{
    public const string Popis = "Formátování data a času (README.md)";

    public static async Task Spustit()
    {
        var d = new DateTime(2025, 3, 14, 9, 5, 0);

        Console.WriteLine(d.ToString("d"));                   // 14.03.2025
        Console.WriteLine(d.ToString("dd.MM.yyyy HH:mm"));    // 14.03.2025 09:05
        Console.WriteLine($"{d:yyyy-MM-dd}");                 // 2025-03-14
        Console.WriteLine(d.ToString("D"));                   // pátek 14. března 2025
    }
}
