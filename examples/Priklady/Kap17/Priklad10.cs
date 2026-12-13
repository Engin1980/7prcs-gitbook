// Ukázka z kapitoly „Asynchronní programování“, oddíl „Čekání a výjimky u Task.WhenAny“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad10;

public static class Priklad
{
    public const string Popis = "Čekání a výjimky u Task.WhenAny";

    public static async Task Spustit()
    {
        static async Task FailAsync(string title, int ms)
        {
            await Task.Delay(ms);
            throw new InvalidOperationException($"Chyba {title}");
        }
        
        static async Task<int> ReturnAsync(int value, int ms)
        {
            await Task.Delay(ms);
            return value;
        }

        Task<int> slow = ReturnAsync(1, 500);
        Task first = await Task.WhenAny(slow, FailAsync("C", 100));

        Console.WriteLine(first.IsFaulted);    // True, výjimka zatím nebyla vyvolána

        try
        {
            await first;                       // až teď se výjimka vyvolá
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);     // Chyba C
        }

        await slow;                          // dokončíme i ostatní úlohy
    }
}
