// Ukázka z kapitoly „Lambda výrazy“, oddíl „Zachytávání lokálních proměnných, jejich životnost a úskalí“
// Zdroj: techniky/lambda-vyrazy/lambda-vyrazy-rozsirujici.md

namespace Kap20.Priklad11;

public static class Priklad
{
    public const string Popis = "Zachytávání lokálních proměnných, jejich životnost a úskalí (lambda-vyrazy-rozsirujici.md)";

    public static async Task Spustit()
    {
        var akce = new List<Action>();

        for (int i = 0; i < 3; i++)
        {
            akce.Add(() => Console.Write(i + " "));
        }
        foreach (var a in akce) a();     // 3 3 3
        Console.WriteLine();

        akce.Clear();
        for (int i = 0; i < 3; i++)
        {
            int kopie = i;               // nová proměnná pro každý průchod
            akce.Add(() => Console.Write(kopie + " "));
        }
        foreach (var a in akce) a();     // 0 1 2
        Console.WriteLine();

        akce.Clear();
        foreach (var c in new[] { 10, 20, 30 })
        {
            akce.Add(() => Console.Write(c + " "));
        }
        foreach (var a in akce) a();     // 10 20 30
    }
}
