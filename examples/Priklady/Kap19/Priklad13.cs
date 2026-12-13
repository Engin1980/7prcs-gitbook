// Ukázka z kapitoly „Práce se soubory“, oddíl „Abstraktní třída Stream a její odvozené typy“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad13;

public static class Priklad
{
    public const string Popis = "Abstraktní třída Stream a její odvozené typy (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        static void WriteGreeting(Stream target)
        {
            using var writer = new StreamWriter(target, leaveOpen: true);
            writer.Write("Ahoj");
        }

        using var file = File.Create("pozdrav.txt");
        WriteGreeting(file);
    }
}
