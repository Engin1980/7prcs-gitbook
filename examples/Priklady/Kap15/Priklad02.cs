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
        int[,] matrix = new int[2, 3]
        {
            { 1, 2, 3 },
            { 4, 5, 6 }
        };
        Console.WriteLine(matrix[1, 2]);       // 6
        Console.WriteLine(matrix.GetLength(0)); // 2 řádky

        int[][] jagged = new int[2][];
        jagged[0] = new[] { 1, 2 };
        jagged[1] = new[] { 3, 4, 5 };
        Console.WriteLine(jagged[1].Length);   // 3
    }
}
