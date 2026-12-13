// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Základní operátory“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad07;

public static class Priklad
{
    public const string Popis = "Základní operátory";

    public static async Task Spustit()
    {
        int a = 7;
        int b = 2;
        Console.WriteLine(a / b);                  // 3
        Console.WriteLine(a % b);                  // 1
        Console.WriteLine((double)a / b);          // 3,5
        Console.WriteLine(a > b && b > 0);         // True
    }
}
