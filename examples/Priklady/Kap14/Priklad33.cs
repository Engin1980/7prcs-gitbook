// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Alias directives“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Seznam = System.Collections.Generic.List<string>;
using Bod = (int X, int Y);

namespace Kap14.Priklad33;

public static class Priklad
{
    public const string Popis = "Alias directives (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        Seznam s = new();
        Bod b = (1, 2);
    }
}
