// Ukázka z kapitoly „Lambda výrazy“, oddíl „Zachytávání lokálních proměnných, jejich životnost a úskalí“
// Zdroj: techniky/lambda-vyrazy/lambda-vyrazy-rozsirujici.md

namespace Kap20.Priklad12;

public static class Priklad
{
    public const string Popis = "Zachytávání lokálních proměnných, jejich životnost a úskalí (lambda-vyrazy-rozsirujici.md)";

    public static async Task Spustit()
    {
        int rate = 10;
        Func<int, int> withVat = price => price + price * rate / 100;

        Console.WriteLine(withVat(100));   // 110
        rate = 20;
        Console.WriteLine(withVat(100));   // 120, lambda vidí novou hodnotu
    }
}
