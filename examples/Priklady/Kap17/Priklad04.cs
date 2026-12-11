// Ukázka z kapitoly „Asynchronní programování“, oddíl „Spuštění asynchronní metody“
// Zdroj: techniky/asynchronni-programovani/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad04;

public static class Priklad
{
    public const string Popis = "Spuštění asynchronní metody (README.md)";

    public static async Task Spustit()
    {
        static async Task VypisAsync()
        {
            await Task.Delay(500);
            Console.WriteLine("Hotovo");
        }

        Task uloha = VypisAsync();      // spuštěno, nečekáme
        Console.WriteLine("Hlavní program pokračuje.");
        await uloha;                    // nyní počkáme na dokončení
    }
}
