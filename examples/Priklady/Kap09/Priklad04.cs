// Ukázka z kapitoly „Datový typ DateTime“, oddíl „Přičítání a odečítání časových intervalů“
// Zdroj: datove-typy/datetime/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad04;

public static class Priklad
{
    public const string Popis = "Přičítání a odečítání časových intervalů (README.md)";

    public static async Task Spustit()
    {
        var date = new DateTime(2025, 1, 31);

        Console.WriteLine(date.AddDays(7));      // 7.2.2025
        Console.WriteLine(date.AddMonths(1));    // 28.2.2025, nejbližší platný den
        Console.WriteLine(date.AddYears(-1));    // 31.1.2024
    }
}
