// Ukázka z kapitoly „Datové typy v C#“, oddíl „TryParse a bezpečná konverze (TryParse)“
// Zdroj: datove-typy/datove-typy-v-c/datove-typy-v-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad22;

public static class Priklad
{
    public const string Popis = "TryParse a bezpečná konverze (TryParse) (datove-typy-v-c-rozsireni.md)";

    public static async Task Spustit()
    {
        Console.Write("Zadejte věk: ");
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int age))
        {
            Console.WriteLine($"Za rok vám bude {age + 1}.");
        }
        else
        {
            Console.WriteLine("Zadaný text není číslo.");
        }
    }
}
