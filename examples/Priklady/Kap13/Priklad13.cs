// Ukázka z kapitoly „Výjimky“, oddíl „Výjimky při práci se soubory“
// Zdroj: techniky/vyjimky/vyjimky-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad13;

public static class Priklad
{
    public const string Popis = "Výjimky při práci se soubory (vyjimky-rozsireni.md)";

    public static async Task Spustit()
    {
        try
        {
            string text = File.ReadAllText("data.txt");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Soubor neexistuje.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("K souboru nemáte přístup.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Chyba při čtení: {ex.Message}");
        }
    }
}
