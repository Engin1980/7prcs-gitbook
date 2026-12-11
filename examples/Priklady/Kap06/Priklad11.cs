// Ukázka z kapitoly „Referenční datové typy“, oddíl „Kompozice objektů“
// Zdroj: datove-typy/referencni-datove-typy/referencni-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap06.Priklad11;

class Motor
{
    public int Vykon { get; init; }
}

class Auto
{
    public string Znacka { get; init; } = "";
    public Motor Motor { get; init; } = new Motor();

    public void Popis() => Console.WriteLine($"{Znacka}, výkon {Motor.Vykon} kW");
}

public static class Priklad
{
    public const string Popis = "Kompozice objektů (referencni-datove-typy-rozsireni.md)";

    public static async Task Spustit()
    {
        var auto = new Auto { Znacka = "Škoda", Motor = new Motor { Vykon = 85 } };
        auto.Popis();   // Škoda, výkon 85 kW
    }
}
