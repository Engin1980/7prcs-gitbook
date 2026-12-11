// Ukázka z kapitoly „Lambda výrazy“, oddíl „Návratové hodnoty a odvození typů“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad04;

public static class Priklad
{
    public const string Popis = "Návratové hodnoty a odvození typů (README.md)";

    public static async Task Spustit()
    {
        // typ delegáta zadáme my, lambda se mu přizpůsobí
        Func<int, double> polovina = c => c / 2.0;

        // od C# 10 si typ odvodí kompilátor sám, pokud uvedeme typy parametrů
        var obsah = (double a, double b) => a * b;      // Func<double, double, double>
        var vypis = (string zprava) => Console.WriteLine(zprava);   // Action<string>

        Console.WriteLine(polovina(7));    // 3,5
        Console.WriteLine(obsah(3, 4));    // 12
        vypis("Hotovo");                   // Hotovo

        // var chyba = x => x * 2;         // chyba kompilace, typ x nelze odvodit
    }
}
