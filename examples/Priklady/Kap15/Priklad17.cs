// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Základní operace LINQ“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad17;

public static class Priklad
{
    public const string Popis = "Základní operace LINQ";

    public static async Task Spustit()
    {
        var students = Data.Students();   // data z úvodu do LINQ
        var print = students.Select(s => new { s.Name, Rating = s.Average < 1.5 ? "výborný" : "dobrý" });

        foreach (var v in print)
        {
            Console.WriteLine($"{v.Name}: {v.Rating}");   // Eva: výborný, Jan: dobrý, ...
        }
        // Console.WriteLine(v.Age);   // chyba kompilace, anonymní typ tuto vlastnost nemá
    }
}
