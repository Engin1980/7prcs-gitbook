// Ukázka z kapitoly „Datové typy v C#“, oddíl „Konstantní a readonly členy“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad11;

class Kruh
{
    public const double Pi = 3.14159;    // konstanta
    public readonly double Polomer;      // nastavitelné jen v konstruktoru

    public Kruh(double polomer)
    {
        Polomer = polomer;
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
