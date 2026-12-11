// Ukázka z kapitoly „Hodnotové datové typy, struct“, oddíl „Kopírování hodnotových typů“
// Zdroj: datove-typy/hodnotove-datove-typy/hodnotove-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap05.Priklad09;

struct Seznam
{
    public int[] Cisla;
}

public static class Priklad
{
    public const string Popis = "Kopírování hodnotových typů (hodnotove-datove-typy-rozsireni.md)";

    public static async Task Spustit()
    {
        var a = new Seznam { Cisla = new[] { 1, 2, 3 } };
        var b = a;
        b.Cisla[0] = 99;
        Console.WriteLine(a.Cisla[0]);   // 99, pole sdílejí obě struktury
    }
}
