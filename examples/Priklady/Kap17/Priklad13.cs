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
        static ValueTask<int> VratHodnotuAsync(Dictionary<int, int> cache, int klic)
        {
            if (cache.TryGetValue(klic, out int hodnota))
                return new ValueTask<int>(hodnota);          // bez alokace úlohy
            return new ValueTask<int>(NacistAsync(klic));
        }

        static async Task<int> NacistAsync(int klic)
        {
            await Task.Delay(100);
            return klic * 2;
        }
    }
}
