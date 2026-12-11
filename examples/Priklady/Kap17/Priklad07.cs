// Ukázka z kapitoly „Asynchronní programování“, oddíl „CancellationToken a rušení operací“
// Zdroj: techniky/asynchronni-programovani/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad07;

public static class Priklad
{
    public const string Popis = "CancellationToken a rušení operací (README.md)";

    public static async Task Spustit()
    {
        static async Task PracujAsync(CancellationToken token)
        {
            for (int i = 1; i <= 10; i++)
            {
                token.ThrowIfCancellationRequested();   // vyhodí výjimku, pokud je zrušeno
                Console.WriteLine($"Krok {i}");
                await Task.Delay(500, token);           // delay reaguje na zrušení sám
            }
        }

        using var zdroj = new CancellationTokenSource();
        zdroj.CancelAfter(1200);                        // zruš po 1,2 s

        try
        {
            await PracujAsync(zdroj.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Operace byla zrušena.");
        }
    }
}
