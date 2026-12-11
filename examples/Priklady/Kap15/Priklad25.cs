// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „ThenBy a vícenásobné řazení“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad25;

public static class Priklad
{
    public const string Popis = "ThenBy a vícenásobné řazení (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        var studenti = Data.Studenti();   // data z úvodu do LINQ

        var serazeni = studenti
            .OrderBy(s => s.Vek)
            .ThenByDescending(s => s.Prumer)
            .Select(s => s.Jmeno);

        Console.WriteLine(string.Join(", ", serazeni));   // Eva, Anna, Petr, Jan
    }
}
