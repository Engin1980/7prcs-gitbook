// Ukázka z kapitoly „Datový typ String“, oddíl „Porovnávání řetězců“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad04;

public static class Priklad
{
    public const string Popis = "Porovnávání řetězců (README.md)";

    public static async Task Spustit()
    {
        Console.WriteLine("abc" == "abc");                                   // True
        Console.WriteLine("abc" == "ABC");                                   // False
        Console.WriteLine(string.Equals("abc", "ABC",
            StringComparison.OrdinalIgnoreCase));                            // True
        Console.WriteLine("a".CompareTo("b"));                               // záporné číslo, "a" je před "b"
    }
}
