// Ukázka z kapitoly „Lambda výrazy“, oddíl „Zachytávání proměnných z okolního kontextu (closures)“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad07;

public static class Priklad
{
    public const string Popis = "Zachytávání proměnných z okolního kontextu (closures) (README.md)";

    public static async Task Spustit()
    {
        int threshold = 20;
        var temperatures = new List<double> { 21.5, 18.0, 25.3, 30.1, 12.7 };

        var above = temperatures.FindAll(t => t > threshold);
        Console.WriteLine(above.Count);   // 3

        threshold = 25;                      // změníme zachycenou proměnnou
        above = temperatures.FindAll(t => t > threshold);
        Console.WriteLine(above.Count);   // 2

        // počítadlo, které si pamatuje stav mezi voláními
        static Func<int> CreateCounter()
        {
            int value = 0;
            return () => ++value;
        }

        var first = CreateCounter();
        var second = CreateCounter();

        Console.WriteLine(first());   // 1
        Console.WriteLine(first());   // 2
        Console.WriteLine(second());   // 1, každé počítadlo má vlastní proměnnou
    }
}
