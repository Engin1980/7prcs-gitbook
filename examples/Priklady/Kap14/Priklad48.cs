// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Default literals a default expressions“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad48;

public static class Priklad
{
    public const string Popis = "Default literals a default expressions (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        int a = default;              // 0
        string? s = default;          // null
        var b = default(DateTime);    // 1. 1. 0001
    }
}
