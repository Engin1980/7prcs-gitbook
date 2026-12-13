// Ukázka z kapitoly „Lambda výrazy“, oddíl „Lambda výrazy bez parametrů, s jedním nebo více parametry“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad03;

public static class Priklad
{
    public const string Popis = "Lambda výrazy bez parametrů, s jedním nebo více parametry (README.md)";

    public static async Task Spustit()
    {
        Action greeting = () => Console.WriteLine("Dobrý den");
        Func<int, int> twice = x => x * 2;
        Func<int, int, int> sum = (a, b) => a + b;
        Func<double, double, double, double> average = (a, b, c) => (a + b + c) / 3;

        greeting();                                   // Dobrý den
        Console.WriteLine(twice(4));               // 8
        Console.WriteLine(sum(2, 3));             // 5
        Console.WriteLine(average(1.0, 2.0, 6.0));    // 3
    }
}
