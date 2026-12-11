// Ukázka z kapitoly „Datové typy v C#“, oddíl „Konstruktor“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap04.Priklad07;   // Ucet z dřívější ukázky

namespace Kap04.Priklad09;

public static class Priklad
{
    public const string Popis = "Konstruktor (README.md)";

    public static async Task Spustit()
    {
        var ucet = new Ucet("Eva", 1000m);
        ucet.Vloz(250m);
        Console.WriteLine(ucet.Zustatek);   // 1250
    }
}
