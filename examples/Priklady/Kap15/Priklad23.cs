// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „SelectMany“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad23;

public static class Priklad
{
    public const string Popis = "SelectMany (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        var classes = new List<List<string>>
        {
            new() { "Eva", "Jan" },
            new() { "Petr" }
        };

        var everyone = classes.SelectMany(t => t);
        Console.WriteLine(string.Join(", ", everyone));   // Eva, Jan, Petr
    }
}
