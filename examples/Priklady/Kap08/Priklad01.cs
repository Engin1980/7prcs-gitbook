// Ukázka z kapitoly „Datový typ String“, oddíl „Charakteristika datového typu String“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad01;

public static class Priklad
{
    public const string Popis = "Charakteristika datového typu String (README.md)";

    public static async Task Spustit()
    {
        string text = "Ahoj";
        Console.WriteLine(text.Length);   // 4
        Console.WriteLine(text[0]);       // A
        Console.WriteLine(text[^1]);      // j, poslední znak
    }
}
