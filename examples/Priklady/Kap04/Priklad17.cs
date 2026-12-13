// Ukázka z kapitoly „Datové typy v C#“, oddíl „Immutable datové typy“
// Zdroj: datove-typy/datove-typy-v-c/datove-typy-v-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad17;

class Point
{
    public int X { get; }
    public int Y { get; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public Point ShiftX(int dx) => new Point(X + dx, Y);   // vrací nový objekt
}

public static class Priklad
{
    public const string Popis = "Immutable datové typy (datove-typy-v-c-rozsireni.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
