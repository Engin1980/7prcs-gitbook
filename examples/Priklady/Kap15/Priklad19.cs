// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Výběr prvků“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad19;

public static class Priklad
{
    public const string Popis = "Výběr prvků (README.md)";

    public static async Task Spustit()
    {
        var students = Data.Students();   // data z úvodu do LINQ

        var jan = students.FirstOrDefault(s => s.Name == "Jan");
        Console.WriteLine(jan?.Age);                              // 22

        var nobody = students.FirstOrDefault(s => s.Name == "Karel");
        Console.WriteLine(nobody == null);                         // True
    }
}
