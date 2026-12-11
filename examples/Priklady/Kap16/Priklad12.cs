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
        Func<int, int> staraVerze = delegate (int x) { return x * 2; };
        Func<int, int> novaVerze = x => x * 2;

        Console.WriteLine(staraVerze(4));   // 8
        Console.WriteLine(novaVerze(4));    // 8
    }
}
