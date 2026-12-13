// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Úvod do LINQ“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad11;

record Student(string Name, int Age, double Average);

public static class Priklad
{
    public const string Popis = "Úvod do LINQ (README.md)";

    public static async Task Spustit()
    {
        var students = new List<Student>
        {
            new("Eva", 20, 1.3),
            new("Jan", 22, 2.0),
            new("Petr", 21, 1.8),
            new("Anna", 20, 1.1)
        };
    }
}
