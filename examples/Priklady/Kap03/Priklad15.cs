// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Základní vstup a výstup“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad15;

public static class Priklad
{
    public const string Popis = "Základní vstup a výstup";

    public static async Task Spustit()
    {
        Console.Write("Zadejte své jméno: ");
        string? name = Console.ReadLine();
        Console.WriteLine($"Ahoj, {name}!");
    }
}
