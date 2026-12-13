// Ukázka z kapitoly „Lambda výrazy“, oddíl „Syntaxe lambda výrazů“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad01;

public static class Priklad
{
    public const string Popis = "Syntaxe lambda výrazů (README.md)";

    public static async Task Spustit()
    {
        Func<int, int> doubleIt = x => x * 2;

        Console.WriteLine(doubleIt(5));   // 10
    }
}
