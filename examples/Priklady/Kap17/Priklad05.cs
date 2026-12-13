// Ukázka z kapitoly „Asynchronní programování“, oddíl „Čekání na dokončení asynchronní operace“
// Zdroj: techniky/asynchronni-programovani/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad05;

public static class Priklad
{
    public const string Popis = "Čekání na dokončení asynchronní operace (README.md)";

    public static async Task Spustit()
    {
        static async Task<int> AddUpAsync(int a, int b)
        {
            await Task.Delay(500);
            return a + b;
        }

        int sum = await AddUpAsync(2, 3);
        Console.WriteLine(sum);          // 5

        // int spatne = AddUpAsync(2, 3).Result;   // blokuje, hrozí deadlock
    }
}
