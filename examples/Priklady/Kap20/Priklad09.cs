// Ukázka z kapitoly „Lambda výrazy“, oddíl „Expression lambdas a statement lambdas“
// Zdroj: techniky/lambda-vyrazy/lambda-vyrazy-rozsirujici.md
using System.Linq.Expressions;

namespace Kap20.Priklad09;

public static class Priklad
{
    public const string Popis = "Expression lambdas a statement lambdas (lambda-vyrazy-rozsirujici.md)";

    public static async Task Spustit()
    {
        // expression lambda jako delegát i jako strom výrazů
        Func<int, bool> jakoDelegat = c => c > 10;
        Expression<Func<int, bool>> jakoStrom = c => c > 10;

        Console.WriteLine(jakoDelegat(15));   // True
        Console.WriteLine(jakoStrom);         // c => (c > 10)

        // statement lambda: více příkazů, jen jako delegát
        Func<int, int> faktorial = n =>
        {
            int vysledek = 1;
            for (int i = 2; i <= n; i++)
            {
                vysledek *= i;
            }
            return vysledek;
        };

        Console.WriteLine(faktorial(5));      // 120
        // Expression<Func<int, int>> chyba = n => { return n; };   // chyba kompilace
    }
}
