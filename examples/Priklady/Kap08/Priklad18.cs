// Ukázka z kapitoly „Datový typ String“, oddíl „Verbatim string literals“
// Zdroj: datove-typy/string/string-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad18;

public static class Priklad
{
    public const string Popis = "Verbatim string literals (string-rozsireni.md)";

    public static async Task Spustit()
    {
        string cesta = @"C:\Users\Eva\Dokumenty";
        string citat = @"Řekla: ""Ahoj""";
        Console.WriteLine(citat);   // Řekla: "Ahoj"
    }
}
