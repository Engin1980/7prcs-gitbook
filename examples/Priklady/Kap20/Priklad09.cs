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
        Func<int, bool> asDelegate = c => c > 10;
        Expression<Func<int, bool>> asExpressionTree = c => c > 10;

        Console.WriteLine(asDelegate(15));   // True
        Console.WriteLine(asExpressionTree);         // c => (c > 10)

        // statement lambda: více příkazů, jen jako delegát
        Func<int, int> factorial = n =>
        {
            int result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        };

        Console.WriteLine(factorial(5));      // 120
        // Expression<Func<int, int>> chyba = n => { return n; };   // chyba kompilace
    }
}
