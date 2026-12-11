// Ukázka z kapitoly „Lambda výrazy“, oddíl „Jednoduché a vícepříkazové lambda výrazy“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad02;

public static class Priklad
{
    public const string Popis = "Jednoduché a vícepříkazové lambda výrazy (README.md)";

    public static async Task Spustit()
    {
        Func<int, int> druhaMocnina = c => c * c;

        Func<int, string> popis = c =>
        {
            if (c < 0)
            {
                return "záporné";
            }

            return c % 2 == 0 ? "sudé" : "liché";
        };

        Console.WriteLine(druhaMocnina(7));   // 49
        Console.WriteLine(popis(-3));         // záporné
        Console.WriteLine(popis(8));          // sudé
    }
}
