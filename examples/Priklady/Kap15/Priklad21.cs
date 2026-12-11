// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „GroupBy a Join“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad21;

public static class Priklad
{
    public const string Popis = "GroupBy a Join (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        var studenti = Data.Studenti();   // data z úvodu do LINQ

        var predmety = new[] { ("Eva", "Matematika"), ("Jan", "Fyzika") };

        var spojeni = studenti.Join(
            predmety,
            s => s.Jmeno,                 // klíč z první kolekce
            p => p.Item1,                 // klíč z druhé kolekce
            (s, p) => $"{s.Jmeno}: {p.Item2}");

        Console.WriteLine(string.Join("; ", spojeni));   // Eva: Matematika; Jan: Fyzika
    }
}
