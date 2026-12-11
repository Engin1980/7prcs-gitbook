// Ukázka z kapitoly „Asynchronní programování“, oddíl „Blokující a neblokující operace“
// Zdroj: techniky/asynchronni-programovani/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad01;

public static class Priklad
{
    public const string Popis = "Blokující a neblokující operace (README.md)";

    public static async Task Spustit()
    {
        Thread.Sleep(2000);          // vlákno stojí 2 sekundy
        await Task.Delay(2000);      // vlákno se uvolní, kód pokračuje za 2 sekundy
    }
}
