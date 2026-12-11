// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Lokální funkce (Local Functions)“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad25;

public static class Priklad
{
    public const string Popis = "Lokální funkce (Local Functions) (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        static int SoucetCtvercu(int[] cisla)
        {
            int soucet = 0;
            foreach (int c in cisla) soucet += Ctverec(c);
            return soucet;

            static int Ctverec(int x) => x * x;
        }
    }
}
