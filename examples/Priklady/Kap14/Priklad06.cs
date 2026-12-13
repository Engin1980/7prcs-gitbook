// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Operátor null-coalescing assignment (??=)“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad06;

public static class Priklad
{
    public const string Popis = "Operátor null-coalescing assignment (??=) (README.md)";

    public static async Task Spustit()
    {
        string? text = null;
        text ??= "výchozí";    // text je nyní "výchozí"
        text ??= "jiná";       // beze změny, text už hodnotu má
    }
}
