// Ukázka z kapitoly „Práce se soubory“, oddíl „Správné uvolňování prostředků pomocí using“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad10;

public static class Priklad
{
    public const string Popis = "Správné uvolňování prostředků pomocí using (README.md)";

    public static async Task Spustit()
    {
        using (var writer = new StreamWriter("a.txt"))
        {
            writer.WriteLine("Ahoj");
        }   // zde se soubor uzavře

        using var reader = new StreamReader("a.txt");   // uzavře se na konci metody
        Console.WriteLine(reader.ReadToEnd());
    }
}
