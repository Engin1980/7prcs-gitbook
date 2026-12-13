// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Klíčové slovo var a implicitní typování“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad15;

public static class Priklad
{
    public const string Popis = "Klíčové slovo var a implicitní typování (README.md)";

    public static async Task Spustit()
    {
        var number = 42;                       // int
        var list = new List<string>();      // List<string>
        // number = "text";                    // chyba kompilace, number je int
    }
}
