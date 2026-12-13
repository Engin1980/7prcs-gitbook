// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Top-level statements“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad03;

public static class Priklad
{
    public const string Popis = "Top-level statements";

    public static async Task Spustit()
    {
        Console.WriteLine("Ahoj, světe");
    }
}
