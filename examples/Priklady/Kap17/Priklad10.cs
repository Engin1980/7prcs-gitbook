// Ukázka z kapitoly „Asynchronní programování“, oddíl „Task.Run a jeho vhodné použití“
// Zdroj: techniky/asynchronni-programovani/asynchronni-programovani-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad10;

public static class Priklad
{
    public const string Popis = "Task.Run a jeho vhodné použití (asynchronni-programovani-rozsireni.md)";

    public static async Task Spustit()
    {
        static long NarocnyVypocet()
        {
            long soucet = 0;
            for (int i = 0; i < 500_000_000; i++) soucet += i;
            return soucet;
        }

        long vysledek = await Task.Run(() => NarocnyVypocet());
        Console.WriteLine(vysledek);
    }
}
