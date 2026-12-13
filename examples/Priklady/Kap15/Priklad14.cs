// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Základní operace LINQ“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad14;

public static class Priklad
{
    public const string Popis = "Základní operace LINQ";

    public static async Task Spustit()
    {
        var students = Data.Students();   // data z úvodu do LINQ
        var young = students.Where(s => s.Age <= 20);   // predikát: Student -> bool

        foreach (var s in young)
        {
            Console.WriteLine(s.Name);   // Eva, Anna
        }
    }
}
