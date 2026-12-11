// Ukázka z kapitoly „Datový typ String“, oddíl „Escape sekvence“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad12;

public static class Priklad
{
    public const string Popis = "Escape sekvence (README.md)";

    public static async Task Spustit()
    {
        Console.WriteLine("Řádek 1\nŘádek 2");
        Console.WriteLine("Řekl: \"Ahoj\"");
        Console.WriteLine("Cesta: C:\\Data");
    }
}
