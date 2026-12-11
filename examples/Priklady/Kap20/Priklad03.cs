// Ukázka z kapitoly „Lambda výrazy“, oddíl „Lambda výrazy bez parametrů, s jedním nebo více parametry“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad03;

public static class Priklad
{
    public const string Popis = "Lambda výrazy bez parametrů, s jedním nebo více parametry (README.md)";

    public static async Task Spustit()
    {
        Action pozdrav = () => Console.WriteLine("Dobrý den");
        Func<int, int> dvakrat = x => x * 2;
        Func<int, int, int> soucet = (a, b) => a + b;
        Func<double, double, double, double> prumer = (a, b, c) => (a + b + c) / 3;

        pozdrav();                                   // Dobrý den
        Console.WriteLine(dvakrat(4));               // 8
        Console.WriteLine(soucet(2, 3));             // 5
        Console.WriteLine(prumer(1.0, 2.0, 6.0));    // 3
    }
}
