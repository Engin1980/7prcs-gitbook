// Ukázka z kapitoly „Asynchronní programování“, oddíl „Rizika paralelního vykonávání v asynchronních přístupech“
// Zdroj: techniky/asynchronni-programovani/asynchronni-programovani-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad20;

public static class Priklad
{
    public const string Popis = "Rizika paralelního vykonávání v asynchronních přístupech (asynchronni-programovani-rozsireni.md)";

    public static async Task Spustit()
    {
        int count = 0;
        var tasks = Enumerable.Range(0, 1000)
            .Select(_ => Task.Run(() => count++));      // nebezpečné: souběh
        await Task.WhenAll(tasks);
        Console.WriteLine(count);                        // často méně než 1000
    }
}
