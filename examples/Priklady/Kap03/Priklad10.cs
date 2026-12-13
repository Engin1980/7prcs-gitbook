// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Podmíněné příkazy“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad10;

public static class Priklad
{
    public const string Popis = "Podmíněné příkazy";

    public static async Task Spustit()
    {
        int day = 2;
        string title = day switch
        {
            1 => "Pondělí",
            2 => "Úterý",
            _ => "Jiný den"
        };
        Console.WriteLine(title);   // Úterý
    }
}
