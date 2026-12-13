// Ukázka z kapitoly „Asynchronní programování“, oddíl „IAsyncEnumerable<T> a await foreach“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad18;

public static class Priklad
{
    public const string Popis = "IAsyncEnumerable<T> a await foreach";

    public static async Task Spustit()
    {
        static IEnumerable<int> EvenNumbers(int limit)
        {
            for (int i = 0; i <= limit; i += 2)
            {
                if (i > 10)
                {
                    yield break;        // konec, i když limit nebyl dosažen
                }

                yield return i;
            }
        }

        Console.WriteLine(string.Join(", ", EvenNumbers(100)));   // 0, 2, 4, 6, 8, 10
    }
}
