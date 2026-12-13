// Ukázka z kapitoly „Práce se soubory“, oddíl „Kódování znaků (Encoding, UTF-8)“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad19;

public static class Priklad
{
    public const string Popis = "Kódování znaků (Encoding, UTF-8) (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        File.WriteAllText("a.txt", "Příliš žluťoučký kůň", Encoding.UTF8);
        string text = File.ReadAllText("a.txt", Encoding.UTF8);
        Console.WriteLine(text);
    }
}
