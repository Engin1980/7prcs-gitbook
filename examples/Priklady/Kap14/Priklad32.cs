// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Using declarations“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad32;

public static class Priklad
{
    public const string Popis = "Using declarations (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        File.WriteAllText("data.txt", "první řádek");

        using var soubor = new StreamReader("data.txt");
        Console.WriteLine(soubor.ReadLine());
        // soubor se uvolní na konci metody
    }
}
