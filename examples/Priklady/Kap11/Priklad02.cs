// Ukázka z kapitoly „Rozhraní“, oddíl „Implementace rozhraní“
// Zdroj: rozhrani.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap11.Priklad01;   // rozhraní IPojmenovany z předchozí ukázky

namespace Kap11.Priklad02;

class Student : IPojmenovany
{
    public string Jmeno { get; }

    public Student(string jmeno)
    {
        Jmeno = jmeno;
    }

    public string Predstav() => $"Jsem student {Jmeno}.";
}

class Ucitel : IPojmenovany
{
    public string Jmeno { get; }

    public Ucitel(string jmeno)
    {
        Jmeno = jmeno;
    }

    public string Predstav() => $"Jsem učitel {Jmeno}.";
}

public static class Priklad
{
    public const string Popis = "Implementace rozhraní (rozhrani.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
