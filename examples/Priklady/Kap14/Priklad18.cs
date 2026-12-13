// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „In, out a ref parametry, Params collections“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad18;

public static class Priklad
{
    public const string Popis = "In, out a ref parametry, Params collections (README.md)";

    public static async Task Spustit()
    {
        static void DoubleIt(ref int x) => x *= 2;

        static bool TryDivide(int a, int b, out int result)
        {
            if (b == 0) { result = 0; return false; }
            result = a / b;
            return true;
        }

        int n = 5;
        DoubleIt(ref n);
        Console.WriteLine(n);                       // 10

        if (TryDivide(10, 2, out int quotient))
            Console.WriteLine(quotient);               // 5
    }
}
