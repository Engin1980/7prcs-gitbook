// Ukázka z kapitoly „Lambda výrazy“, oddíl „Rozdíl mezi lambda výrazy a pojmenovanými metodami“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad06;

public static class Priklad
{
    public const string Popis = "Rozdíl mezi lambda výrazy a pojmenovanými metodami (README.md)";

    public static async Task Spustit()
    {
        // pojmenovaná (lokální) funkce
        static bool JeSude(int cislo) => cislo % 2 == 0;

        var cisla = new List<int> { 1, 2, 3, 4, 5, 6 };

        var a = cisla.FindAll(JeSude);              // předání metody pojmenované
        var b = cisla.FindAll(c => c % 2 == 0);     // totéž pomocí lambdy

        Console.WriteLine(string.Join(",", a));     // 2,4,6
        Console.WriteLine(string.Join(",", b));     // 2,4,6
    }
}
