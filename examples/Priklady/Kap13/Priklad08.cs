// Ukázka z kapitoly „Výjimky“, oddíl „Filtrování výjimek (when)“
// Zdroj: techniky/vyjimky/vyjimky-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad08;

public static class Priklad
{
    public const string Popis = "Filtrování výjimek (when) (vyjimky-rozsireni.md)";

    public static async Task Spustit()
    {
        static void Download(string address) =>
            throw new HttpRequestException("Server vrátil chybu.", null, System.Net.HttpStatusCode.NotFound);

        try
        {
            Download("https://example.com");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.WriteLine("Stránka neexistuje.");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Jiná chyba sítě: {ex.Message}");
        }
    }
}
