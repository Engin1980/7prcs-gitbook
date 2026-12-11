// Ukázka z kapitoly „Datový typ String“, oddíl „Porovnávání řetězců s ohledem na kulturu“
// Zdroj: datove-typy/string/string-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad16;

public static class Priklad
{
    public const string Popis = "Porovnávání řetězců s ohledem na kulturu (string-rozsireni.md)";

    public static async Task Spustit()
    {
        string[] slova = { "cena", "chata", "hora", "dům" };

        Array.Sort(slova, StringComparer.Ordinal);
        Console.WriteLine(string.Join(", ", slova));   // cena, chata, dům, hora

        Array.Sort(slova, StringComparer.Create(new CultureInfo("cs-CZ"), false));
        Console.WriteLine(string.Join(", ", slova));   // cena, dům, hora, chata
    }
}
