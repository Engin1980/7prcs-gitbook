// Ukázka z kapitoly „Datový typ DateTime“, oddíl „Vytváření a inicializace hodnot DateTime“
// Zdroj: datove-typy/datetime/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad01;

public static class Priklad
{
    public const string Popis = "Vytváření a inicializace hodnot DateTime (README.md)";

    public static async Task Spustit()
    {
        var date = new DateTime(2025, 3, 14);                    // 14. 3. 2025, 00:00:00
        var time = new DateTime(2025, 3, 14, 9, 30, 0);            // 14. 3. 2025, 09:30:00

        Console.WriteLine(time.Year);          // 2025
        Console.WriteLine(time.DayOfWeek);     // Friday
        Console.WriteLine(DateTime.IsLeapYear(2024));   // True, přestupný rok
        Console.WriteLine(DateTime.DaysInMonth(2025, 2)); // 28
    }
}
