// Ukázka z kapitoly „Asynchronní programování“, oddíl „Čekání a výjimky u Task.WhenAll“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad09;

public static class Priklad
{
    public const string Popis = "Čekání a výjimky u Task.WhenAll";

    public static async Task Spustit()
    {
        static async Task FailAsync(string title, int ms)
        {
            await Task.Delay(ms);
            throw new InvalidOperationException($"Chyba {title}");
        }

        Task all = Task.WhenAll(FailAsync("A", 100), FailAsync("B", 200));

        try
        {
            await all;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);                       // Chyba A, jen první výjimka

            foreach (var inner in all.Exception!.InnerExceptions)
            {
                Console.WriteLine(inner.Message);              // Chyba A, Chyba B
            }
        }
    }
}
