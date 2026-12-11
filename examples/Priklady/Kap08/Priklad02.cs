// Ukázka z kapitoly „Datový typ String“, oddíl „Deklarace a inicializace řetězců“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad02;

public static class Priklad
{
    public const string Popis = "Deklarace a inicializace řetězců (README.md)";

    public static async Task Spustit()
    {
        string a = "Ostrava";
        string b = "";                // prázdný řetězec
        string? c = null;             // žádný řetězec

        Console.WriteLine(string.IsNullOrEmpty(b));        // True
        Console.WriteLine(string.IsNullOrWhiteSpace("  "));// True
        Console.WriteLine(string.IsNullOrEmpty(c));        // True
    }
}
