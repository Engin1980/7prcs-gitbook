// Ukázka z kapitoly „Hodnotové datové typy, struct“, oddíl „readonly struct“
// Zdroj: datove-typy/hodnotove-datove-typy/hodnotove-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap05.Priklad06;

readonly struct Point
{
    public int X { get; }
    public int Y { get; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public Point Shift(int dx, int dy) => new Point(X + dx, Y + dy);
}

public static class Priklad
{
    public const string Popis = "readonly struct (hodnotove-datove-typy-rozsireni.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
