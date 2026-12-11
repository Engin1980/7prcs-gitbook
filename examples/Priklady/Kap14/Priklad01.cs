// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Tuple a ValueTuple“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad01;

public static class Priklad
{
    public const string Popis = "Tuple a ValueTuple (README.md)";

    public static async Task Spustit()
    {
        (string, int) osoba = ("Eva", 30);
        Console.WriteLine(osoba.Item1);   // Eva
        Console.WriteLine(osoba.Item2);   // 30
    }
}
