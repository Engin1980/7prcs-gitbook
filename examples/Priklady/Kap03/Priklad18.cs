// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Jmenné prostory (namespace)“
// Zdroj: basics/jazyk-c.md
// s using na začátku souboru: krátký název
using System.IO;

namespace Kap03.Priklad18;

public static class Priklad
{
    public const string Popis = "Jmenné prostory (namespace) (jazyk-c.md)";

    public static async Task Spustit()
    {
        File.WriteAllText("data.txt", "ukázkový text");

        string text2 = File.ReadAllText("data.txt");
        Console.WriteLine(text2);
    }
}
