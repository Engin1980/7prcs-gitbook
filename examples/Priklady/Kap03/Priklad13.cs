// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Cykly“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad13;

public static class Priklad
{
    public const string Popis = "Cykly";

    public static async Task Spustit()
    {
        string[] cities = { "Ostrava", "Brno", "Praha" };
        foreach (string city in cities)
        {
            Console.WriteLine(city);
        }
    }
}
