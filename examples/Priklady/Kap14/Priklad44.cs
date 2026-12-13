// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Ref returns a ref locals“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad44;

public static class Priklad
{
    public const string Popis = "Ref returns a ref locals (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        static ref int Find(int[] array, int index) => ref array[index];

        int[] data = { 1, 2, 3 };
        ref int element = ref Find(data, 1);
        element = 99;
        Console.WriteLine(data[1]);   // 99
    }
}
