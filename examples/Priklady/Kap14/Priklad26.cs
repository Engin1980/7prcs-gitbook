// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Lambda výrazy a anonymní funkce“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad26;

public static class Priklad
{
    public const string Popis = "Lambda výrazy a anonymní funkce (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        Func<int, int> dvojnasobek = x => x * 2;
        Console.WriteLine(dvojnasobek(5));   // 10
    }
}
