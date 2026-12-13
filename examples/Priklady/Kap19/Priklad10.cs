// Ukázka z kapitoly „Práce se soubory“, oddíl „Třídy StreamReader a StreamWriter“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad10;

public static class Priklad
{
    public const string Popis = "Třídy StreamReader a StreamWriter (README.md)";

    public static async Task Spustit()
    {
        using (var writer = new StreamWriter("log.txt"))
        {
            writer.WriteLine("První řádek");
            writer.WriteLine("Druhý řádek");
        }

        using (var reader = new StreamReader("log.txt"))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }
    }
}
