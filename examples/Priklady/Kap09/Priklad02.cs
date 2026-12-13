// Ukázka z kapitoly „Datový typ DateTime“, oddíl „Získávání aktuálního data a času“
// Zdroj: datove-typy/datetime/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad02;

public static class Priklad
{
    public const string Popis = "Získávání aktuálního data a času (README.md)";

    public static async Task Spustit()
    {
        DateTime now = DateTime.Now;
        DateTime today = DateTime.Today;

        Console.WriteLine(now);              // např. 14.03.2025 9:30:12
        Console.WriteLine(today);             // 14.03.2025 0:00:00
        Console.WriteLine(now.TimeOfDay);    // 09:30:12.1234567
    }
}
