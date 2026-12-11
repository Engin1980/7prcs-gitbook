// Ukázka z kapitoly „Records“, oddíl „Deklarace a vytváření záznamů“
// Zdroj: datove-typy/record.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap07.Priklad01;

public record Osoba
{
    public string Jmeno { get; init; } = "";
    public int Vek { get; init; }
}

public static class Priklad
{
    public const string Popis = "Deklarace a vytváření záznamů (record.md)";

    public static async Task Spustit()
    {
        var a = new Osoba { Jmeno = "Eva", Vek = 30 };
        var b = new Osoba { Jmeno = "Eva", Vek = 30 };

        Console.WriteLine(a == b);                 // True, rovnost podle hodnot
        Console.WriteLine(ReferenceEquals(a, b));  // False, jde o dva objekty
        Console.WriteLine(a);                      // Osoba { Jmeno = Eva, Vek = 30 }
    }
}
