// Ukázka z kapitoly „Výjimky“, oddíl „Vnořené bloky try-catch“
// Zdroj: techniky/vyjimky/vyjimky-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad07;

public static class Priklad
{
    public const string Popis = "Vnořené bloky try-catch (vyjimky-rozsireni.md)";

    public static async Task Spustit()
    {
        foreach (string soubor in new[] { "a.txt", "b.txt" })
        {
            try
            {
                try
                {
                    Console.WriteLine(File.ReadAllText(soubor).Length);
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine($"{soubor} chybí, pokračujeme.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Neočekávaná chyba: {ex.Message}");
                break;
            }
        }
    }
}
