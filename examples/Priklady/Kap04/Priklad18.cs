// Ukázka z kapitoly „Datové typy v C#“, oddíl „Bitové operátory“
// Zdroj: datove-typy/datove-typy-v-c/datove-typy-v-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad18;

public static class Priklad
{
    public const string Popis = "Bitové operátory (datove-typy-v-c-rozsireni.md)";

    public static async Task Spustit()
    {
        int a = 0b1100;             // 12
        int b = 0b1010;             // 10
        Console.WriteLine(a & b);   // 8  (0b1000)
        Console.WriteLine(a | b);   // 14 (0b1110)
        Console.WriteLine(a ^ b);   // 6  (0b0110)
        Console.WriteLine(a << 1);  // 24, posun doleva odpovídá násobení dvěma
    }
}
