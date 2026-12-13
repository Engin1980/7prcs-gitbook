// Ukázka z kapitoly „Datový typ String“, oddíl „Rozdělování a spojování řetězců“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad08;

public static class Priklad
{
    public const string Popis = "Rozdělování a spojování řetězců (README.md)";

    public static async Task Spustit()
    {
        string line = "Eva;Jan;Petr";
        string[] names = line.Split(';');
        Console.WriteLine(names.Length);               // 3
        Console.WriteLine(string.Join(", ", names));   // Eva, Jan, Petr
    }
}
