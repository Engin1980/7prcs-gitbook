// Ukázka z kapitoly „Polymorfismus“, oddíl „Přetěžování metod“
// Zdroj: polymorfismus.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap12.Priklad03;

class Kalkulacka
{
    public int Secti(int a, int b) => a + b;
    public double Secti(double a, double b) => a + b;
    public int Secti(int a, int b, int c) => a + b + c;
}

public static class Priklad
{
    public const string Popis = "Přetěžování metod (polymorfismus.md)";

    public static async Task Spustit()
    {
        var k = new Kalkulacka();
        Console.WriteLine(k.Secti(1, 2));        // 3, vybrána verze s int
        Console.WriteLine(k.Secti(1.5, 2.5));    // 4, verze s double
        Console.WriteLine(k.Secti(1, 2, 3));     // 6, verze se třemi parametry
    }
}
