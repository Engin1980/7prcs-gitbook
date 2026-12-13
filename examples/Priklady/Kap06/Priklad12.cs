// Ukázka z kapitoly „Referenční datové typy“, oddíl „Kompozice objektů“
// Zdroj: datove-typy/referencni-datove-typy/referencni-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap06.Priklad12;

class Engine
{
    public int Power { get; init; }
}

class Car
{
    public string Brand { get; init; } = "";
    public Engine Engine { get; init; } = new Engine();

    public void Description() => Console.WriteLine($"{Brand}, výkon {Engine.Power} kW");
}

public static class Priklad
{
    public const string Popis = "Kompozice objektů (referencni-datove-typy-rozsireni.md)";

    public static async Task Spustit()
    {
        var car = new Car { Brand = "Škoda", Engine = new Engine { Power = 85 } };
        car.Description();   // Škoda, výkon 85 kW
    }
}
