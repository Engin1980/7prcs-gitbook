// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Caller Information Attributes“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad40;

public static class Priklad
{
    public const string Popis = "Caller Information Attributes (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        static void Loguj(string zprava,
            [CallerMemberName] string metoda = "",
            [CallerLineNumber] int radek = 0)
        {
            Console.WriteLine($"{metoda}:{radek} {zprava}");
        }
    }
}
