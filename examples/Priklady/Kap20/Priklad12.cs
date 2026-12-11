// Ukázka z kapitoly „Lambda výrazy“, oddíl „Zachytávání lokálních proměnných, jejich životnost a úskalí“
// Zdroj: techniky/lambda-vyrazy/lambda-vyrazy-rozsirujici.md

namespace Kap20.Priklad12;

public static class Priklad
{
    public const string Popis = "Zachytávání lokálních proměnných, jejich životnost a úskalí (lambda-vyrazy-rozsirujici.md)";

    public static async Task Spustit()
    {
        int sazba = 10;
        Func<int, int> sDph = cena => cena + cena * sazba / 100;

        Console.WriteLine(sDph(100));   // 110
        sazba = 20;
        Console.WriteLine(sDph(100));   // 120, lambda vidí novou hodnotu
    }
}
