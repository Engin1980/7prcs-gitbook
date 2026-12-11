// Ukázka z kapitoly „Hodnotové datové typy, struct“, oddíl „Deklarace a vytváření struktur“
// Zdroj: datove-typy/hodnotove-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap05.Priklad03;

struct Bod
{
    public int X;
    public int Y;
}

public static class Priklad
{
    public const string Popis = "Deklarace a vytváření struktur (README.md)";

    public static async Task Spustit()
    {
        Bod a = new Bod { X = 1, Y = 2 };
        Bod b = a;          // kopie celé struktury
        b.X = 100;

        Console.WriteLine(a.X);   // 1
        Console.WriteLine(b.X);   // 100
    }
}
