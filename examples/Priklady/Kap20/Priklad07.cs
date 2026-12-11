// Ukázka z kapitoly „Lambda výrazy“, oddíl „Zachytávání proměnných z okolního kontextu (closures)“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad07;

public static class Priklad
{
    public const string Popis = "Zachytávání proměnných z okolního kontextu (closures) (README.md)";

    public static async Task Spustit()
    {
        int prah = 20;
        var teploty = new List<double> { 21.5, 18.0, 25.3, 30.1, 12.7 };

        var nad = teploty.FindAll(t => t > prah);
        Console.WriteLine(nad.Count);   // 3

        prah = 25;                      // změníme zachycenou proměnnou
        nad = teploty.FindAll(t => t > prah);
        Console.WriteLine(nad.Count);   // 2

        // počítadlo, které si pamatuje stav mezi voláními
        static Func<int> VytvorPocitadlo()
        {
            int hodnota = 0;
            return () => ++hodnota;
        }

        var prvni = VytvorPocitadlo();
        var druhe = VytvorPocitadlo();

        Console.WriteLine(prvni());   // 1
        Console.WriteLine(prvni());   // 2
        Console.WriteLine(druhe());   // 1, každé počítadlo má vlastní proměnnou
    }
}
