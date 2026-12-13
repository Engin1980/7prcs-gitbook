// Ukázka z kapitoly „Datové typy v C#“, oddíl „Konstantní a readonly členy“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad16;

class Circle
{
    public const double Pi = 3.14159;    // konstanta
    public readonly double Radius;      // nastavitelné jen v konstruktoru

    public Circle(double radius)
    {
        Radius = radius;
    }
}

public static class Priklad
{
    public const string Popis = "Konstantní a readonly členy (README.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
