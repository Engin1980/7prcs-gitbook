// Ukázka z kapitoly „Datové typy v C#“, oddíl „Value equality a reference equality“
// Zdroj: datove-typy/datove-typy-v-c/datove-typy-v-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad20;

class Osoba { public string Jmeno { get; set; } = ""; }

public static class Priklad
{
    public const string Popis = "Value equality a reference equality (datove-typy-v-c-rozsireni.md)";

    public static async Task Spustit()
    {
        var o1 = new Osoba { Jmeno = "Eva" };
        var o2 = new Osoba { Jmeno = "Eva" };
        var o3 = o1;

        Console.WriteLine(o1 == o2);                   // False, různé objekty
        Console.WriteLine(o1 == o3);                   // True, stejná reference
        Console.WriteLine(ReferenceEquals(o1, o2));    // False
        Console.WriteLine(o1.Equals(o2));              // False, výchozí Equals srovnává reference
    }
}
