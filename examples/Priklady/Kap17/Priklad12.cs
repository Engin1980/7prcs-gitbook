// Ukázka z kapitoly „Asynchronní programování“, oddíl „Best practices při návrhu asynchronních metod“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad12;

public static class Priklad
{
    public const string Popis = "Best practices při návrhu asynchronních metod";

    public static async Task Spustit()
    {
        static long Compute(int n)
        {
            long sum = 0;
            for (int i = 0; i < n; i++) sum += i % 7;
            return sum;
        }

        var stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < 4; i++) Compute(300_000_000);        // čtyři výpočty po sobě
        Console.WriteLine($"Postupně: {stopwatch.ElapsedMilliseconds} ms");

        stopwatch.Restart();
        var tasks = Enumerable.Range(0, 4).Select(_ => Task.Run(() => Compute(300_000_000)));
        await Task.WhenAll(tasks);                              // čtyři výpočty současně
        Console.WriteLine($"Paralelně: {stopwatch.ElapsedMilliseconds} ms");
    }
}
