// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Základní vstup a výstup“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad16;

public static class Priklad
{
    public const string Popis = "Základní vstup a výstup";

    public static async Task Spustit()
    {
        Console.Write("Zadejte věk: ");
        int age = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"Za rok vám bude {age + 1}.");
    }
}
