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
        (string, int) person = ("Eva", 30);
        Console.WriteLine(person.Item1);   // Eva
        Console.WriteLine(person.Item2);   // 30
    }
}
