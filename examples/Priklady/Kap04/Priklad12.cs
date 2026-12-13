// Ukázka z kapitoly „Datové typy v C#“, oddíl „Vlastnosti, getter a setter“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad12;

class Counter
{
    public int Value { get; private set; }    // čtení všude, zápis jen uvnitř třídy

    public void Increase() => Value++;
}

public static class Priklad
{
    public const string Popis = "Vlastnosti, getter a setter";

    public static async Task Spustit()
    {
        var p = new Counter();
        p.Increase();
        Console.WriteLine(p.Value);   // 1
        // p.Value = 5;               // chyba kompilace, set je private
    }
}
