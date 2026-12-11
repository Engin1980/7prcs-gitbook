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
        var zvys = (ref int h) => h++;

        int cislo = 5;
        zvys(ref cislo);
        Console.WriteLine(cislo);   // 6

        // výchozí hodnota parametru (C# 12) a nevyužité parametry
        var pozdrav = (string jmeno = "světe") => $"Ahoj, {jmeno}!";
        Console.WriteLine(pozdrav());          // Ahoj, světe!
        Console.WriteLine(pozdrav("Petře"));   // Ahoj, Petře!

        Func<int, int, int> jenPrvni = (x, _) => x;   // druhý parametr ignorujeme
    }
}
