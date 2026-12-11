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
        string radek = "Eva;Jan;Petr";
        string[] jmena = radek.Split(';');
        Console.WriteLine(jmena.Length);               // 3
        Console.WriteLine(string.Join(", ", jmena));   // Eva, Jan, Petr
    }
}
