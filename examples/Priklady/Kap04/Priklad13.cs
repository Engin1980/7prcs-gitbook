// Ukázka z kapitoly „Datové typy v C#“, oddíl „Statické třídy a statický konstruktor“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad13;

static class Matematika
{
    public static readonly double[] Mocniny;

    static Matematika()
    {
        Mocniny = new double[] { 1, 2, 4, 8 };
    }

    public static double Dvojnasobek(double x) => x * 2;
}

public static class Priklad
{
    public const string Popis = "Statické třídy a statický konstruktor (README.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
