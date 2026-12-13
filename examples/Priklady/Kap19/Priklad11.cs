// Ukázka z kapitoly „Práce se soubory“, oddíl „Zpracování výjimek při práci se soubory“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad11;

public static class Priklad
{
    public const string Popis = "Zpracování výjimek při práci se soubory (README.md)";

    public static async Task Spustit()
    {
        try
        {
            string text = File.ReadAllText("neexistuje.txt");
            Console.WriteLine(text);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Soubor nebyl nalezen.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Nemáte oprávnění číst soubor.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Chyba při práci se souborem: {ex.Message}");
        }
    }
}
