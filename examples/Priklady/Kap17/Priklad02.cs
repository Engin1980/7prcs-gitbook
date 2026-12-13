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
        static async Task<string> DownloadAsync(string address)
        {
            using var client = new HttpClient();
            Console.WriteLine("Zahajuji stahování...");
            string content = await client.GetStringAsync(address);
            Console.WriteLine("Staženo.");
            return content;
        }
    }
}
