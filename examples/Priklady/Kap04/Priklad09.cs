// Ukázka z kapitoly „Datové typy v C#“, oddíl „Vlastnosti, getter a setter“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad09;

class Person
{
    private int age;

    public int Age
    {
        get { return age; }
        set
        {
            if (value < 0) throw new ArgumentException("Věk nesmí být záporný.");
            age = value;
        }
    }
}

public static class Priklad
{
    public const string Popis = "Vlastnosti, getter a setter (README.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
