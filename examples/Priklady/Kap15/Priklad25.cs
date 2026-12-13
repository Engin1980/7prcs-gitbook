// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „GroupBy a Join“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad25;

public static class Priklad
{
    public const string Popis = "GroupBy a Join (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        var students = Data.Students();   // data z úvodu do LINQ

        var subjects = new[] { ("Eva", "Matematika"), ("Jan", "Fyzika") };

        var connection = students.Join(
            subjects,
            s => s.Name,                 // klíč z první kolekce
            p => p.Item1,                 // klíč z druhé kolekce
            (s, p) => $"{s.Name}: {p.Item2}");

        Console.WriteLine(string.Join("; ", connection));   // Eva: Matematika; Jan: Fyzika
    }
}
