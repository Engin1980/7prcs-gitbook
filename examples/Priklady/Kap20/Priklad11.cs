// Ukázka z kapitoly „Lambda výrazy“, oddíl „Zachytávání lokálních proměnných, jejich životnost a úskalí“
// Zdroj: techniky/lambda-vyrazy/lambda-vyrazy-rozsirujici.md

namespace Kap20.Priklad11;

public static class Priklad
{
    public const string Popis = "Zachytávání lokálních proměnných, jejich životnost a úskalí (lambda-vyrazy-rozsirujici.md)";

    public static async Task Spustit()
    {
        var action = new List<Action>();

        for (int i = 0; i < 3; i++)
        {
            action.Add(() => Console.Write(i + " "));
        }
        foreach (var a in action) a();     // 3 3 3
        Console.WriteLine();

        action.Clear();
        for (int i = 0; i < 3; i++)
        {
            int copy = i;               // nová proměnná pro každý průchod
            action.Add(() => Console.Write(copy + " "));
        }
        foreach (var a in action) a();     // 0 1 2
        Console.WriteLine();

        action.Clear();
        foreach (var c in new[] { 10, 20, 30 })
        {
            action.Add(() => Console.Write(c + " "));
        }
        foreach (var a in action) a();     // 10 20 30
    }
}
