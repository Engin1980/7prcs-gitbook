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
        var students = Data.Studenti();   // data z úvodu do LINQ

        var sorted = students
            .OrderBy(s => s.Age)
            .ThenByDescending(s => s.Average)
            .Select(s => s.Name);

        Console.WriteLine(string.Join(", ", sorted));   // Eva, Anna, Petr, Jan
    }
}
