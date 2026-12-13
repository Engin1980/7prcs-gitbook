// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Cykly“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad11;

public static class Priklad
{
    public const string Popis = "Cykly";

    public static async Task Spustit()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Průchod {i}");
        }
    }
}
