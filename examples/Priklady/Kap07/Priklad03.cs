// Ukázka z kapitoly „Records“, oddíl „Výrazy with“
// Zdroj: datove-typy/record.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap07.Priklad02;   // Point z dřívější ukázky

namespace Kap07.Priklad03;

public static class Priklad
{
    public const string Popis = "Výrazy with (record.md)";

    public static async Task Spustit()
    {
        var p1 = new Point(3, 4);
        var p2 = p1 with { Y = 10 };

        Console.WriteLine(p1);   // Point { X = 3, Y = 4 }, původní záznam se nezměnil
        Console.WriteLine(p2);   // Point { X = 3, Y = 10 }
    }
}
