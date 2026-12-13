// Ukázka z kapitoly „Práce se soubory“, oddíl „File.ReadAllTextAsync a File.WriteAllTextAsync“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad16;

public static class Priklad
{
    public const string Popis = "File.ReadAllTextAsync a File.WriteAllTextAsync (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        await File.WriteAllTextAsync("zprava.txt", "Ahoj z asynchronního kódu");
        string text = await File.ReadAllTextAsync("zprava.txt");
        Console.WriteLine(text);

        using var reader = new StreamReader("zprava.txt");
        string? line = await reader.ReadLineAsync();
    }
}
