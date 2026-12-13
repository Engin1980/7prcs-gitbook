// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Partial classes, partial methods a partial properties“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad43;

partial class Person { public string Name { get; set; } = ""; }

partial class Person { public void Greeting() => Console.WriteLine(Name); }

public static class Priklad
{
    public const string Popis = "Partial classes, partial methods a partial properties (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        // soubor Person.Data.cs

        // soubor Person.Chovani.cs
    }
}
