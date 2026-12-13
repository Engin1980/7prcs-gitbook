// Ukázka z kapitoly „Delegáti a události“, oddíl „Anonymní metody“
// Zdroj: techniky/delegati-a-udalosti/delegati-a-udalosti-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad12;

public static class Priklad
{
    public const string Popis = "Anonymní metody (delegati-a-udalosti-rozsireni.md)";

    public static async Task Spustit()
    {
        Func<int, int> oldVersion = delegate (int x) { return x * 2; };
        Func<int, int> newVersion = x => x * 2;

        Console.WriteLine(oldVersion(4));   // 8
        Console.WriteLine(newVersion(4));    // 8
    }
}
