// Ukázka z kapitoly „Datové typy v C#“, oddíl „Datový typ enum“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad05;

enum Day { Monday = 1, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

public static class Priklad
{
    public const string Popis = "Datový typ enum";

    public static async Task Spustit()
    {
        Day today = Day.Wednesday;
        Console.WriteLine(today);          // Wednesday
        Console.WriteLine((int)today);     // 3, Monday = 1, Tuesday = 2, Wednesday = 3

        Day fromNumber = (Day)5;
        Console.WriteLine(fromNumber);        // Friday
    }
}
