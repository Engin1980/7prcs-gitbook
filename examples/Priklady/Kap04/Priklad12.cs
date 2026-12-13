// Ukázka z kapitoly „Datové typy v C#“, oddíl „Statické metody, vlastnosti a pole“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad12;

class Counter
{
    public static int Created { get; private set; }

    public Counter()
    {
        Created++;
    }

    public static string Description() => $"Vytvořeno objektů: {Created}";
}

public static class Priklad
{
    public const string Popis = "Statické metody, vlastnosti a pole (README.md)";

    public static async Task Spustit()
    {
        new Counter();
        new Counter();
        Console.WriteLine(Counter.Description());   // Vytvořeno objektů: 2
    }
}
