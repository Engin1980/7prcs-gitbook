// Ukázka z kapitoly „Lambda výrazy“, oddíl „Návratové hodnoty a odvození typů“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad04;

public static class Priklad
{
    public const string Popis = "Návratové hodnoty a odvození typů (README.md)";

    public static async Task Spustit()
    {
        // typ delegáta zadáme my, lambda se mu přizpůsobí
        Func<int, double> half = c => c / 2.0;

        // od C# 10 si typ odvodí kompilátor sám, pokud uvedeme typy parametrů
        var content = (double a, double b) => a * b;      // Func<double, double, double>
        var print = (string message) => Console.WriteLine(message);   // Action<string>

        Console.WriteLine(half(7));    // 3,5
        Console.WriteLine(content(3, 4));    // 12
        print("Hotovo");                   // Hotovo

        // var chyba = x => x * 2;         // chyba kompilace, typ x nelze odvodit
    }
}
