// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Generické typy a metody“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad22;

class Box<T>
{
    public T Content { get; set; } = default!;
}

public static class Priklad
{
    public const string Popis = "Generické typy a metody (README.md)";

    public static async Task Spustit()
    {
        static void Swap<T>(ref T a, ref T b)
        {
            (a, b) = (b, a);
        }

        int x = 1, y = 2;
        Swap(ref x, ref y);
        Console.WriteLine($"{x}, {y}");   // 2, 1


        var k = new Box<string> { Content = "dárek" };
    }
}
