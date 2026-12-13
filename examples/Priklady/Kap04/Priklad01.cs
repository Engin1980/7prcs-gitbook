// Ukázka z kapitoly „Datové typy v C#“, oddíl „Hodnotové a referenční typy“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad01;

public static class Priklad
{
    public const string Popis = "Hodnotové a referenční typy (README.md)";

    public static async Task Spustit()
    {
        int a = 5;
        int b = a;      // kopie hodnoty
        b = 10;
        Console.WriteLine(a);   // 5, proměnná a se nezměnila

        int[] array1 = { 1, 2, 3 };
        int[] array2 = array1;    // kopie odkazu, ne dat
        array2[0] = 99;
        Console.WriteLine(array1[0]);   // 99, obě proměnné ukazují na stejné pole
    }
}
