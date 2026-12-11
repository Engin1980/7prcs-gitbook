// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Jednorozměrná a vícerozměrná pole“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad02;

public static class Priklad
{
    public const string Popis = "Jednorozměrná a vícerozměrná pole (README.md)";

    public static async Task Spustit()
    {
        int[,] matice = new int[2, 3]
        {
            { 1, 2, 3 },
            { 4, 5, 6 }
        };
        Console.WriteLine(matice[1, 2]);       // 6
        Console.WriteLine(matice.GetLength(0)); // 2 řádky

        int[][] zubate = new int[2][];
        zubate[0] = new[] { 1, 2 };
        zubate[1] = new[] { 3, 4, 5 };
        Console.WriteLine(zubate[1].Length);   // 3
    }
}
