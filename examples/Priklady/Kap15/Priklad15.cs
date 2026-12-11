// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Výběr prvků“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad15;

public static class Priklad
{
    public const string Popis = "Výběr prvků (README.md)";

    public static async Task Spustit()
    {
        var studenti = Data.Studenti();   // data z úvodu do LINQ

        var jan = studenti.FirstOrDefault(s => s.Jmeno == "Jan");
        Console.WriteLine(jan?.Vek);                              // 22

        var nikdo = studenti.FirstOrDefault(s => s.Jmeno == "Karel");
        Console.WriteLine(nikdo == null);                         // True
    }
}
