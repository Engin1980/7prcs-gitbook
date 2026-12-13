// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Klíčové slovo dynamic“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad45;

public static class Priklad
{
    public const string Popis = "Klíčové slovo dynamic (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        dynamic x = "text";
        Console.WriteLine(x.Length);   // 4, ověří se za běhu
        x = 42;
        Console.WriteLine(x + 1);      // 43
    }
}
