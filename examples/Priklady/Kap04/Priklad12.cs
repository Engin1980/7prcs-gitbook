// Ukázka z kapitoly „Datové typy v C#“, oddíl „Statické metody, vlastnosti a pole“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad12;

class Pocitadlo
{
    public static int Vytvoreno { get; private set; }

    public Pocitadlo()
    {
        Vytvoreno++;
    }

    public static string Popis() => $"Vytvořeno objektů: {Vytvoreno}";
}

public static class Priklad
{
    public const string Popis = "Statické metody, vlastnosti a pole (README.md)";

    public static async Task Spustit()
    {
        new Pocitadlo();
        new Pocitadlo();
        Console.WriteLine(Pocitadlo.Popis());   // Vytvořeno objektů: 2
    }
}
