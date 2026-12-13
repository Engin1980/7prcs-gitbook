// Ukázka z kapitoly „Records“, oddíl „Deklarace a vytváření záznamů“
// Zdroj: datove-typy/record.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap07.Priklad01;

public record Person
{
    public string Name { get; init; } = "";
    public int Age { get; init; }
}

public static class Priklad
{
    public const string Popis = "Deklarace a vytváření záznamů (record.md)";

    public static async Task Spustit()
    {
        var a = new Person { Name = "Eva", Age = 30 };
        var b = new Person { Name = "Eva", Age = 30 };

        Console.WriteLine(a == b);                 // True, rovnost podle hodnot
        Console.WriteLine(ReferenceEquals(a, b));  // False, jde o dva objekty
        Console.WriteLine(a);                      // Person { Name = Eva, Age = 30 }
    }
}
