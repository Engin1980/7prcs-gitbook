// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Základní operace LINQ“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad16;

public static class Priklad
{
    public const string Popis = "Základní operace LINQ";

    public static async Task Spustit()
    {
        var students = Data.Students();   // data z úvodu do LINQ
        var names = students.Select(s => s.Name);          // IEnumerable<string>
        var yearsTo100 = students.Select(s => 100 - s.Age);   // IEnumerable<int>

        Console.WriteLine(string.Join(", ", names));   // Eva, Jan, Petr, Anna
    }
}
