// Ukázka z kapitoly „Hodnotové datové typy, struct“, oddíl „Konstruktor struktur“
// Zdroj: datove-typy/hodnotove-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap05.Priklad05;

struct Point
{
    public int X { get; }
    public int Y { get; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public static class Priklad
{
    public const string Popis = "Konstruktor struktur (README.md)";

    public static async Task Spustit()
    {
        var p = new Point(3, 4);
        var q = new Point();      // výchozí konstruktor, X = 0, Y = 0
        Console.WriteLine($"{p.X}, {p.Y}");   // 3, 4
    }
}
