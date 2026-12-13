// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Generická třída“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad26;

class Box<T>
{
    public T Content { get; set; } = default!;

    public void Print() => Console.WriteLine($"V krabici je: {Content}");
}

public static class Priklad
{
    public const string Popis = "Generická třída";

    public static async Task Spustit()
    {
        var gift = new Box<string> { Content = "dárek" };
        var number = new Box<int> { Content = 42 };

        gift.Print();   // V krabici je: dárek
        number.Print();   // V krabici je: 42
        // gift.Content = 5;   // chyba kompilace, Content je string
    }
}
