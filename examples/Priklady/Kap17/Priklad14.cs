// Ukázka z kapitoly „Asynchronní programování“, oddíl „Rizika paralelního vykonávání v asynchronních přístupech“
// Zdroj: techniky/asynchronni-programovani/asynchronni-programovani-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad14;

public static class Priklad
{
    public const string Popis = "Rizika paralelního vykonávání v asynchronních přístupech (asynchronni-programovani-rozsireni.md)";

    public static async Task Spustit()
    {
        int pocet = 0;
        var ulohy = Enumerable.Range(0, 1000)
            .Select(_ => Task.Run(() => pocet++));      // nebezpečné: souběh
        await Task.WhenAll(ulohy);
        Console.WriteLine(pocet);                        // často méně než 1000
    }
}
