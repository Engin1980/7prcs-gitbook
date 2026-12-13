// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Extension Methods“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad17;

static class StringExtensions
{
    public static bool IsEmpty(this string? text) =>
        string.IsNullOrWhiteSpace(text);
}

public static class Priklad
{
    public const string Popis = "Extension Methods";

    public static async Task Spustit()
    {
        string? input = null;
        Console.WriteLine(input.IsEmpty());   // True, metoda funguje i na null
    }
}
