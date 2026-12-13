// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Základní operace LINQ“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad15;

public static class Priklad
{
    public const string Popis = "Základní operace LINQ";

    public static async Task Spustit()
    {
        var students = Data.Students();   // data z úvodu do LINQ
        var byAverage = students.OrderBy(s => s.Average);              // od nejlepšího
        var byAgeDescending = students.OrderByDescending(s => s.Age);   // od nejstaršího

        Console.WriteLine(string.Join(", ", byAverage.Select(s => s.Name)));   // Anna, Eva, Petr, Jan
    }
}
