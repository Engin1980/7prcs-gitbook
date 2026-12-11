// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Ref returns a ref locals“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad35;

public static class Priklad
{
    public const string Popis = "Ref returns a ref locals (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        static ref int Najdi(int[] pole, int index) => ref pole[index];

        int[] data = { 1, 2, 3 };
        ref int prvek = ref Najdi(data, 1);
        prvek = 99;
        Console.WriteLine(data[1]);   // 99
    }
}
