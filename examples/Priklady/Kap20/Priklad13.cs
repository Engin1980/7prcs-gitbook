// Ukázka z kapitoly „Lambda výrazy“, oddíl „Zachytávání lokálních proměnných, jejich životnost a úskalí“
// Zdroj: techniky/lambda-vyrazy/lambda-vyrazy-rozsirujici.md

namespace Kap20.Priklad13;

public static class Priklad
{
    public const string Popis = "Zachytávání lokálních proměnných, jejich životnost a úskalí (lambda-vyrazy-rozsirujici.md)";

    public static async Task Spustit()
    {
        Action? occurred = null;
        Action handler = () => Console.WriteLine("Odběr");

        occurred += handler;
        occurred?.Invoke();    // Odběr

        occurred -= handler;     // lambdu máme v proměnné, jde odhlásit
        occurred?.Invoke();    // nic se nevypíše, delegát je prázdný
    }
}
