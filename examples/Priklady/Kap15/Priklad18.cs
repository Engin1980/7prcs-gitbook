// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Agregační operace“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad18;

public static class Priklad
{
    public const string Popis = "Agregační operace (README.md)";

    public static async Task Spustit()
    {
        var students = Data.Students();   // data z úvodu do LINQ

        Console.WriteLine(students.Count());                        // 4
        Console.WriteLine(students.Count(s => s.Age > 20));         // 2
        Console.WriteLine(students.Average(s => s.Average));         // 1,55 (přesně 1,5499999999999998, double je přibližný)
        Console.WriteLine(students.Max(s => s.Age));                // 22
        Console.WriteLine(students.Sum(s => s.Age));                // 83
    }
}
