// Ukázka z kapitoly „Lambda výrazy“, oddíl „Předávání lambda výrazů jako parametrů metod“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad05;

public static class Priklad
{
    public const string Popis = "Předávání lambda výrazů jako parametrů metod (README.md)";

    public static async Task Spustit()
    {
        var temperatures = new List<double> { 21.5, 18.0, 25.3, 30.1, 12.7 };

        // parametr metody FindAll je delegát Predicate<double>
        var warm = temperatures.FindAll(t => t > 20);
        Console.WriteLine(string.Join(", ", warm));   // 21,5, 25,3, 30,1

        // vlastní metoda, která přijímá lambdu
        static void Repeat(int count, Action action)
        {
            for (int i = 0; i < count; i++)
            {
                action();
            }
        }

        Repeat(3, () => Console.WriteLine("Ahoj"));
    }
}
