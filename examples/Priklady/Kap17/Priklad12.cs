// Ukázka z kapitoly „Asynchronní programování“, oddíl „IAsyncEnumerable\<T\> a await foreach“
// Zdroj: techniky/asynchronni-programovani/asynchronni-programovani-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad12;

public static class Priklad
{
    public const string Popis = "IAsyncEnumerable<T> a await foreach (asynchronni-programovani-rozsireni.md)";

    public static async Task Spustit()
    {
        static async IAsyncEnumerable<int> GenerateAsync()
        {
            for (int i = 1; i <= 3; i++)
            {
                await Task.Delay(300);
                yield return i;
            }
        }

        await foreach (int number in GenerateAsync())
        {
            Console.WriteLine(number);   // 1, 2, 3 s odstupem 300 ms
        }
    }
}
