// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Okamžité vyhodnocení LINQ dotazů“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad19;

public static class Priklad
{
    public const string Popis = "Okamžité vyhodnocení LINQ dotazů (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        var cisla = new List<int> { 1, 2, 3 };

        var snimek = cisla.Where(c => c > 1).ToList();   // vyhodnoceno hned
        cisla.Add(20);
        Console.WriteLine(snimek.Count);                 // beze změny
    }
}
