// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Expression-bodied members“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad32;

class Circle
{
    public double Radius { get; init; }
    public double Area => Math.PI * Radius * Radius;           // vlastnost
    public string Description() => $"Kruh o poloměru {Radius}";  // metoda
}

public static class Priklad
{
    public const string Popis = "Expression-bodied members (specificke-konstrukce-c-rozsireni.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
