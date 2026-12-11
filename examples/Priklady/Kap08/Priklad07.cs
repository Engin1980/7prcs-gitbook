// Ukázka z kapitoly „Datový typ String“, oddíl „Odstraňování bílých znaků“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad07;

public static class Priklad
{
    public const string Popis = "Odstraňování bílých znaků (README.md)";

    public static async Task Spustit()
    {
        string vstup = "   Ahoj světe  \n";
        Console.WriteLine($"[{vstup.Trim()}]");   // [Ahoj světe]
        Console.WriteLine(vstup.ToUpper());       //    AHOJ SVĚTE
    }
}
