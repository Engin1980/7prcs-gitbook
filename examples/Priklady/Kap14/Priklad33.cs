// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Alias directives“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using StringList = System.Collections.Generic.List<string>;
using Point = (int X, int Y);

namespace Kap14.Priklad33;

public static class Priklad
{
    public const string Popis = "Alias directives (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        StringList s = new();
        Point b = (1, 2);
    }
}
