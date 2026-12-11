// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Práce s kolekcemi pomocí LINQ“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad16;

public static class Priklad
{
    public const string Popis = "Práce s kolekcemi pomocí LINQ (README.md)";

    public static async Task Spustit()
    {
        var studenti = Data.Studenti();   // data z úvodu do LINQ

        var podleJmena = studenti.ToDictionary(s => s.Jmeno, s => s.Prumer);
        Console.WriteLine(podleJmena["Eva"]);    // 1,3

        var jmenaVelkymi = studenti.Select(s => s.Jmeno.ToUpper()).ToArray();
        Console.WriteLine(string.Join(" ", jmenaVelkymi));   // EVA JAN PETR ANNA
    }
}
