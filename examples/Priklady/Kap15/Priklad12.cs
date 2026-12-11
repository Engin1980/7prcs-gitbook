// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Syntaxe LINQ“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad12;

public static class Priklad
{
    public const string Popis = "Syntaxe LINQ (README.md)";

    public static async Task Spustit()
    {
        var studenti = Data.Studenti();   // data z úvodu do LINQ

        // method syntax
        var a = studenti.Where(s => s.Prumer < 1.5).Select(s => s.Jmeno);

        // query syntax
        var b = from s in studenti
                where s.Prumer < 1.5
                select s.Jmeno;

        Console.WriteLine(string.Join(", ", a));   // Eva, Anna
    }
}
