// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Procházení kolekcí pomocí foreach“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad09;

public static class Priklad
{
    public const string Popis = "Procházení kolekcí pomocí foreach (README.md)";

    public static async Task Spustit()
    {
        var numbers = new List<int> { 12, 8, 20 };

        foreach (int c in numbers)
        {
            Console.WriteLine(c);
        }
        // foreach (int c in numbers) numbers.Remove(c);   // InvalidOperationException
    }
}
