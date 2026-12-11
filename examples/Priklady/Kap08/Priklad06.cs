// Ukázka z kapitoly „Datový typ String“, oddíl „Získávání podřetězců“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad06;

public static class Priklad
{
    public const string Popis = "Získávání podřetězců (README.md)";

    public static async Task Spustit()
    {
        string s = "Programování";
        Console.WriteLine(s.Substring(0, 7));   // Program
        Console.WriteLine(s.Substring(7));      // ování
        Console.WriteLine(s[0..7]);             // Program
    }
}
