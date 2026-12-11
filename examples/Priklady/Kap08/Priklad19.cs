// Ukázka z kapitoly „Datový typ String“, oddíl „Raw string literals“
// Zdroj: datove-typy/string/string-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad19;

public static class Priklad
{
    public const string Popis = "Raw string literals (string-rozsireni.md)";

    public static async Task Spustit()
    {
        string jmeno = "Eva";
        string json = $$"""
            {
                "jmeno": "{{jmeno}}",
                "aktivni": true
            }
            """;
        Console.WriteLine(json);
    }
}
