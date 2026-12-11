// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Partial classes, partial methods a partial properties“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad34;

partial class Osoba { public string Jmeno { get; set; } = ""; }

partial class Osoba { public void Pozdrav() => Console.WriteLine(Jmeno); }

public static class Priklad
{
    public const string Popis = "Partial classes, partial methods a partial properties (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        // soubor Osoba.Data.cs

        // soubor Osoba.Chovani.cs
    }
}
