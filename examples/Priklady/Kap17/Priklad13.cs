// Ukázka z kapitoly „Asynchronní programování“, oddíl „ValueTask a ValueTask\<T\>“
// Zdroj: techniky/asynchronni-programovani/asynchronni-programovani-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad13;

public static class Priklad
{
    public const string Popis = "ValueTask a ValueTask<T> (asynchronni-programovani-rozsireni.md)";

    public static async Task Spustit()
    {
        static ValueTask<int> GetValueAsync(Dictionary<int, int> cache, int key)
        {
            if (cache.TryGetValue(key, out int value))
                return new ValueTask<int>(value);          // bez alokace úlohy
            return new ValueTask<int>(LoadValueAsync(key));
        }

        static async Task<int> LoadValueAsync(int key)
        {
            await Task.Delay(100);
            return key * 2;
        }
    }
}
