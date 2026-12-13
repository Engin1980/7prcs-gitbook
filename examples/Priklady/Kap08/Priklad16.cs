// Ukázka z kapitoly „Datový typ String“, oddíl „StringComparison“
// Zdroj: datove-typy/string/string-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad16;

public static class Priklad
{
    public const string Popis = "StringComparison (string-rozsireni.md)";

    public static async Task Spustit()
    {
        string a = "soubor.TXT";
        Console.WriteLine(a.EndsWith(".txt"));                                  // False
        Console.WriteLine(a.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)); // True
        Console.WriteLine(a.IndexOf("TXT", StringComparison.Ordinal));          // 7
    }
}
