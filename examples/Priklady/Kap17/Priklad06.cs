// Ukázka z kapitoly „Asynchronní programování“, oddíl „Task.WhenAll a Task.WhenAny“
// Zdroj: techniky/asynchronni-programovani/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad06;

public static class Priklad
{
    public const string Popis = "Task.WhenAll a Task.WhenAny (README.md)";

    public static async Task Spustit()
    {
        static async Task<int> NacteniAsync(string nazev, int ms)
        {
            await Task.Delay(ms);
            Console.WriteLine($"{nazev} hotovo");
            return ms;
        }

        // sekvenčně: trvá přibližně 3 sekundy
        int a = await NacteniAsync("A", 1000);
        int b = await NacteniAsync("B", 2000);

        // souběžně: trvá přibližně 2 sekundy
        Task<int> t1 = NacteniAsync("A", 1000);
        Task<int> t2 = NacteniAsync("B", 2000);
        int[] vysledky = await Task.WhenAll(t1, t2);
        Console.WriteLine(vysledky.Sum());   // 3000

        Task<int> prvni = await Task.WhenAny(t1, t2);   // první dokončená úloha
    }
}
