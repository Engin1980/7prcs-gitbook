// Ukázka z kapitoly „Hodnotové datové typy, struct“, oddíl „Členové struktur“
// Zdroj: datove-typy/hodnotove-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap05.Priklad04;

struct Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public double Distance() => Math.Sqrt(X * X + Y * Y);

    public override string ToString() => $"[{X}; {Y}]";
}

public static class Priklad
{
    public const string Popis = "Členové struktur (README.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
