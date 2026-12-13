// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Přetěžování operátorů, implicitní a explicitní typování“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad13;

readonly struct Vector
{
    public int X { get; }
    public int Y { get; }
    public Vector(int x, int y) { X = x; Y = y; }

    public static Vector operator +(Vector a, Vector b) => new(a.X + b.X, a.Y + b.Y);
    public override string ToString() => $"({X}, {Y})";
}

public static class Priklad
{
    public const string Popis = "Přetěžování operátorů, implicitní a explicitní typování (README.md)";

    public static async Task Spustit()
    {
        var v = new Vector(1, 2) + new Vector(3, 4);
        Console.WriteLine(v);   // (4, 6)
    }
}
