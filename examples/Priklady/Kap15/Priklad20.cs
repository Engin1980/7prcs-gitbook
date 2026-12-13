// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Práce s kolekcemi pomocí LINQ“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad20;

public static class Priklad
{
    public const string Popis = "Práce s kolekcemi pomocí LINQ (README.md)";

    public static async Task Spustit()
    {
        var students = Data.Students();   // data z úvodu do LINQ

        var byName = students.ToDictionary(s => s.Name, s => s.Average);
        Console.WriteLine(byName["Eva"]);    // 1,3

        var upperCaseNames = students.Select(s => s.Name.ToUpper()).ToArray();
        Console.WriteLine(string.Join(" ", upperCaseNames));   // EVA JAN PETR ANNA
    }
}
