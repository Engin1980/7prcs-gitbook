// Ukázka z kapitoly „Asynchronní programování“, oddíl „Klíčová slova async a await“
// Zdroj: techniky/asynchronni-programovani/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad02;

public static class Priklad
{
    public const string Popis = "Klíčová slova async a await (README.md)";

    public static async Task Spustit()
    {
        static async Task<string> StahniAsync(string adresa)
        {
            using var klient = new HttpClient();
            Console.WriteLine("Zahajuji stahování...");
            string obsah = await klient.GetStringAsync(adresa);
            Console.WriteLine("Staženo.");
            return obsah;
        }
    }
}
