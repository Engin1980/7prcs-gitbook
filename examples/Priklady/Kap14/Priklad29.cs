// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Property patterns“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap14.Priklad28;   // Uzivatel z dřívější ukázky

namespace Kap14.Priklad29;

public static class Priklad
{
    public const string Popis = "Property patterns (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        static string Typ(Uzivatel u) => u switch
        {
            { Email: null } => "bez e-mailu",
            { Email: var e } when e.EndsWith("@firma.cz") => "interní",
            _ => "externí"
        };
    }
}
