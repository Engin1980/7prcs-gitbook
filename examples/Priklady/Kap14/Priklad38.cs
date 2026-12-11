// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Target-typed new expressions“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad38;

public static class Priklad
{
    public const string Popis = "Target-typed new expressions (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        List<string> seznam = new();
        Osoba o = new() { Jmeno = "Eva" };
    }
}
