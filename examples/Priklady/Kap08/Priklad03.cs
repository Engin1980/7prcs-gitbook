// Ukázka z kapitoly „Datový typ String“, oddíl „Spojování řetězců“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad03;

public static class Priklad
{
    public const string Popis = "Spojování řetězců (README.md)";

    public static async Task Spustit()
    {
        string name = "Eva";
        string surname = "Nováková";
        string whole = name + " " + surname;
        Console.WriteLine(whole);   // Eva Nováková
    }
}
