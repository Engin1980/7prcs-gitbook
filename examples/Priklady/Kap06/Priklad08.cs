// Ukázka z kapitoly „Referenční datové typy“, oddíl „Init-only vlastnosti“
// Zdroj: datove-typy/referencni-datove-typy/referencni-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap06.Priklad08;

class Address
{
    public string Street { get; init; } = "";
    public string City { get; init; } = "";
}

public static class Priklad
{
    public const string Popis = "Init-only vlastnosti (referencni-datove-typy-rozsireni.md)";

    public static async Task Spustit()
    {
        var a = new Address { Street = "Hlavní 1", City = "Ostrava" };
        // a.City = "Praha";   // chyba kompilace, hodnotu nelze po vytvoření změnit
    }
}
