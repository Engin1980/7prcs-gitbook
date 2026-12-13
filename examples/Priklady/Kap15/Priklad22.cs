// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Any, All a Contains“
// Zdroj: datove-typy/kolekce/kolekce-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad22;

public static class Priklad
{
    public const string Popis = "Any, All a Contains (kolekce-rozsireni.md)";

    public static async Task Spustit()
    {
        var students = Data.Studenti();   // data z úvodu do LINQ

        Console.WriteLine(students.Any(s => s.Average < 1.2));    // True
        Console.WriteLine(students.All(s => s.Age >= 20));       // True
        Console.WriteLine(students.Any());                       // True, kolekce není prázdná
    }
}
