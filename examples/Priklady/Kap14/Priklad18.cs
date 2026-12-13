// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Index a Range operátory“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad18;

public static class Priklad
{
    public const string Popis = "Index a Range operátory (README.md)";

    public static async Task Spustit()
    {
        int[] array = { 10, 20, 30, 40, 50 };

        Console.WriteLine(array[^1]);                         // 50
        Console.WriteLine(string.Join(",", array[1..3]));     // 20,30
        Console.WriteLine(string.Join(",", array[..2]));      // 10,20
        Console.WriteLine(string.Join(",", array[^2..]));     // 40,50

        string s = "Programování";
        Console.WriteLine(s[..7]);                           // Program
    }
}
