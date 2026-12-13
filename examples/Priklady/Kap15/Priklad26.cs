// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Anonymní typy“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad26;

public static class Priklad
{
    public const string Popis = "Anonymní typy (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        var students = Data.Studenti();   // data z úvodu do LINQ

        var selection = students.Select(s => new { s.Name, Adult = s.Age >= 21 });
        foreach (var v in selection)
        {
            Console.WriteLine($"{v.Name}: {v.Adult}");
        }
    }
}
