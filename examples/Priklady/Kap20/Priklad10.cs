// Ukázka z kapitoly „Lambda výrazy“, oddíl „Typované a implicitně typované parametry“
// Zdroj: techniky/lambda-vyrazy/lambda-vyrazy-rozsirujici.md

namespace Kap20.Priklad10;

public static class Priklad
{
    public const string Popis = "Typované a implicitně typované parametry (lambda-vyrazy-rozsirujici.md)";

    public static async Task Spustit()
    {
        // implicitní typy, odvozeno z Func<int, int, int>
        Func<int, int, int> a = (x, y) => x + y;

        // explicitní typy, nutné pro var
        var b = (int x, int y) => x + y;

        // modifikátory vyžadují explicitní typy
        var increase = (ref int h) => h++;

        int number = 5;
        increase(ref number);
        Console.WriteLine(number);   // 6

        // výchozí hodnota parametru (C# 12) a nevyužité parametry
        var greeting = (string name = "světe") => $"Ahoj, {name}!";
        Console.WriteLine(greeting());          // Ahoj, světe!
        Console.WriteLine(greeting("Petře"));   // Ahoj, Petře!

        Func<int, int, int> firstOnly = (x, _) => x;   // druhý parametr ignorujeme
    }
}
