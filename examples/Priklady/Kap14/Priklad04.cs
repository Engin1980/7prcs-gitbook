// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Operátor null-coalescing (??)“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad04;

public static class Priklad
{
    public const string Popis = "Operátor null-coalescing (??) (README.md)";

    public static async Task Spustit()
    {
        string? jmeno = null;
        string zobrazit = jmeno ?? "neznámé";
        Console.WriteLine(zobrazit);   // neznámé
    }
}
