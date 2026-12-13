// Ukázka z kapitoly „Datové typy v C#“, oddíl „Datový typ enum“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad04;

enum Day { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

public static class Priklad
{
    public const string Popis = "Datový typ enum (README.md)";

    public static async Task Spustit()
    {
        Day today = Day.Wednesday;
        Console.WriteLine(today);          // Wednesday
        Console.WriteLine((int)today);     // 2

        if (today == Day.Saturday || today == Day.Sunday)
        {
            Console.WriteLine("Víkend");
        }
    }
}
