// Ukázka z kapitoly „Datový typ String“, oddíl „Porovnávání řetězců s ohledem na kulturu“
// Zdroj: datove-typy/string/string-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad17;

public static class Priklad
{
    public const string Popis = "Porovnávání řetězců s ohledem na kulturu (string-rozsireni.md)";

    public static async Task Spustit()
    {
        string[] words = { "cena", "chata", "hora", "dům" };

        Array.Sort(words, StringComparer.Ordinal);
        Console.WriteLine(string.Join(", ", words));   // cena, chata, dům, hora

        Array.Sort(words, StringComparer.Create(new CultureInfo("cs-CZ"), false));
        Console.WriteLine(string.Join(", ", words));   // cena, dům, hora, chata
    }
}
