// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Primary constructors“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad38;

class Ticker(int start)
{
    public int Next() => start++;                 // start se chová jako pole třídy
    public string Description() => $"Příští hodnota: {start}";
}

public static class Priklad
{
    public const string Popis = "Primary constructors";

    public static async Task Spustit()
    {
        var c = new Ticker(10);
        Console.WriteLine(c.Next());    // 10
        Console.WriteLine(c.Description());    // Příští hodnota: 11
        // Console.WriteLine(c.start); // chyba kompilace, parametr není veřejný člen
    }
}
