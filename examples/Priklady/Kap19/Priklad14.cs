// Ukázka z kapitoly „Práce se soubory“, oddíl „MemoryStream“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad14;

public static class Priklad
{
    public const string Popis = "MemoryStream (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        using var memory = new MemoryStream();
        using (var writer = new StreamWriter(memory, leaveOpen: true))
        {
            writer.Write("Text v paměti");
        }

        memory.Position = 0;                            // přetočíme na začátek
        using var reader = new StreamReader(memory);
        Console.WriteLine(reader.ReadToEnd());          // Text v paměti
    }
}
