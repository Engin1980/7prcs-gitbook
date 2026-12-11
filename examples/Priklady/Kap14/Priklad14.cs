// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „In, out a ref parametry, Params collections“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad14;

public static class Priklad
{
    public const string Popis = "In, out a ref parametry, Params collections (README.md)";

    public static async Task Spustit()
    {
        static void Zdvojnasob(ref int x) => x *= 2;

        static bool ZkusDelit(int a, int b, out int vysledek)
        {
            if (b == 0) { vysledek = 0; return false; }
            vysledek = a / b;
            return true;
        }

        int n = 5;
        Zdvojnasob(ref n);
        Console.WriteLine(n);                       // 10

        if (ZkusDelit(10, 2, out int podil))
            Console.WriteLine(podil);               // 5
    }
}
