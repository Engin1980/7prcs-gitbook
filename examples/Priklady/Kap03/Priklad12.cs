// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Cykly“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad12;

public static class Priklad
{
    public const string Popis = "Cykly";

    public static async Task Spustit()
    {
        int n = 10;
        while (n > 0)
        {
            n -= 4;
        }
        Console.WriteLine(n);   // -2

        do
        {
            n++;
        } while (n < 0);
        Console.WriteLine(n);   // 0
    }
}
