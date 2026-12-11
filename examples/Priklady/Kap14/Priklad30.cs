// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Primary constructors“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad30;

class Osoba(string jmeno, int vek)
{
    public string Jmeno { get; } = jmeno;
    public int Vek => vek;
}

public static class Priklad
{
    public const string Popis = "Primary constructors (specificke-konstrukce-c-rozsireni.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
