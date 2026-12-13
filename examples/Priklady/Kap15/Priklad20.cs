// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „GroupBy a Join“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad20;

public static class Priklad
{
    public const string Popis = "GroupBy a Join (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        var students = Data.Studenti();   // data z úvodu do LINQ

        var byAge = students.GroupBy(s => s.Age);
        foreach (var ageGroup in byAge)
        {
            Console.WriteLine($"{ageGroup.Key}: {string.Join(", ", ageGroup.Select(s => s.Name))}");
        }
        // 20: Eva, Anna
        // 22: Jan
        // 21: Petr
    }
}
