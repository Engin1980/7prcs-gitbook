// Ukázka z kapitoly „Lambda výrazy“, oddíl „Předávání lambda výrazů jako parametrů metod“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad05;

public static class Priklad
{
    public const string Popis = "Předávání lambda výrazů jako parametrů metod (README.md)";

    public static async Task Spustit()
    {
        var teploty = new List<double> { 21.5, 18.0, 25.3, 30.1, 12.7 };

        // parametr metody FindAll je delegát Predicate<double>
        var tepla = teploty.FindAll(t => t > 20);
        Console.WriteLine(string.Join(", ", tepla));   // 21,5, 25,3, 30,1

        // vlastní metoda, která přijímá lambdu
        static void Opakuj(int pocet, Action akce)
        {
            for (int i = 0; i < pocet; i++)
            {
                akce();
            }
        }

        Opakuj(3, () => Console.WriteLine("Ahoj"));
    }
}
