// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Základní syntaxe jazyka C#“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad01;

public static class Priklad
{
    public const string Popis = "Základní syntaxe jazyka C#";

    public static async Task Spustit()
    {
        int a = 5;
        int b = 7;
        Console.WriteLine(a + b);
    }
}
