// Ukázka z kapitoly „Referenční datové typy“, oddíl „Init-only vlastnosti“
// Zdroj: datove-typy/referencni-datove-typy/referencni-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap06.Priklad08;

class Adresa
{
    public string Ulice { get; init; } = "";
    public string Mesto { get; init; } = "";
}

public static class Priklad
{
    public const string Popis = "Init-only vlastnosti (referencni-datove-typy-rozsireni.md)";

    public static async Task Spustit()
    {
        var a = new Adresa { Ulice = "Hlavní 1", Mesto = "Ostrava" };
        // a.Mesto = "Praha";   // chyba kompilace, hodnotu nelze po vytvoření změnit
    }
}
