// Ukázka z kapitoly „Records“, oddíl „Positional records“
// Zdroj: datove-typy/record.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap07.Priklad02;

public record Point(int X, int Y);

public static class Priklad
{
    public const string Popis = "Positional records (record.md)";

    public static async Task Spustit()
    {
        var p = new Point(3, 4);
        Console.WriteLine(p);         // Point { X = 3, Y = 4 }
        Console.WriteLine(p.X);       // 3

        var (x, y) = p;               // rozklad (deconstruction)
        Console.WriteLine(x + y);     // 7
    }
}
