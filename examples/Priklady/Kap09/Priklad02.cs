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
        DateTime ted = DateTime.Now;
        DateTime dnes = DateTime.Today;

        Console.WriteLine(ted);              // např. 14.03.2025 9:30:12
        Console.WriteLine(dnes);             // 14.03.2025 0:00:00
        Console.WriteLine(ted.TimeOfDay);    // 09:30:12.1234567
    }
}
