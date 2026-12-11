// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Klíčové slovo var a implicitní typování“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad12;

public static class Priklad
{
    public const string Popis = "Klíčové slovo var a implicitní typování (README.md)";

    public static async Task Spustit()
    {
        var cislo = 42;                       // int
        var seznam = new List<string>();      // List<string>
        // cislo = "text";                    // chyba kompilace, cislo je int
    }
}
