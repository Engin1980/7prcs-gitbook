// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Pojmenované a nepojmenované tuples“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad02;

public static class Priklad
{
    public const string Popis = "Pojmenované a nepojmenované tuples (README.md)";

    public static async Task Spustit()
    {
        (string Name, int Age) person = ("Eva", 30);
        Console.WriteLine($"{person.Name} je stará {person.Age} let.");

        static (int Min, int Max) FindExtremes(int[] numbers) =>
            (numbers.Min(), numbers.Max());

        var result = FindExtremes(new[] { 4, 9, 2, 7 });
        Console.WriteLine($"{result.Min} až {result.Max}");   // 2 až 9
    }
}
