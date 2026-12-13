// Ukázka z kapitoly „Hodnotové datové typy, struct“, oddíl „ref struct“
// Zdroj: datove-typy/hodnotove-datove-typy/hodnotove-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap05.Priklad07;

public static class Priklad
{
    public const string Popis = "ref struct (hodnotove-datove-typy-rozsireni.md)";

    public static async Task Spustit()
    {
        int[] numbers = { 1, 2, 3, 4, 5 };
        Span<int> slice = numbers.AsSpan(1, 3);   // pohled na prvky 2, 3, 4
        slice[0] = 20;
        Console.WriteLine(numbers[1]);            // 20, Span nekopíruje data
    }
}
