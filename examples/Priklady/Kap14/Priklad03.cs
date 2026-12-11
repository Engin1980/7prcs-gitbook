// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Deconstruction“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad03;

public static class Priklad
{
    public const string Popis = "Deconstruction (README.md)";

    public static async Task Spustit()
    {
        static (int Min, int Max) NajdiExtremy(int[] cisla) => (cisla.Min(), cisla.Max());
        (string Jmeno, int Vek) osoba = ("Eva", 30);

        var (min, max) = NajdiExtremy(new[] { 4, 9, 2, 7 });
        Console.WriteLine(min);    // 2

        var (jmeno, _) = osoba;    // druhý prvek ignorujeme
    }
}
