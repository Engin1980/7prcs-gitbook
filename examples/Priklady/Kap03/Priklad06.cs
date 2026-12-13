// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Rozsah platnosti“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad06;

public static class Priklad
{
    public const string Popis = "Rozsah platnosti";

    public static async Task Spustit()
    {
        int a = 1;
        if (a > 0)
        {
            int b = 2;
            Console.WriteLine(a + b);   // 3
        }
        // Console.WriteLine(b);   // chyba kompilace, b mimo blok neexistuje
    }
}
