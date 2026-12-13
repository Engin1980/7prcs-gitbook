// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Extension Methods“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad13;

static class StringExtensions
{
    public static int WordCount(this string text) =>
        text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
}

public static class Priklad
{
    public const string Popis = "Extension Methods (README.md)";

    public static async Task Spustit()
    {
        Console.WriteLine("Ahoj krásný světe".WordCount());   // 3
    }
}
