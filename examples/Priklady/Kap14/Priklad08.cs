// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Null-conditional operátor (?. a ?[])“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad08;

public static class Priklad
{
    public const string Popis = "Null-conditional operátor (?. a ?[]) (README.md)";

    public static async Task Spustit()
    {
        string? nickname = null;
        int? length = nickname?.Length;          // null, nevznikne výjimka
        Console.WriteLine(length ?? 0);           // 0

        int[]? array = null;
        int? first = array?[0];                   // null
    }
}
