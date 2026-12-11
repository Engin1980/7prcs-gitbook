// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Discard operator (_)“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad37;

public static class Priklad
{
    public const string Popis = "Discard operator (_) (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        if (int.TryParse("123", out _))
        {
            Console.WriteLine("Je to číslo.");
        }
        var (nazev, _) = ("Eva", 30);
    }
}
