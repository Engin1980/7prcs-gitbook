// Ukázka z kapitoly „Referenční datové typy“, oddíl „NullReferenceException“
// Zdroj: datove-typy/referencni-datove-typy/referencni-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap06.Priklad01;   // Person z dřívější ukázky

namespace Kap06.Priklad10;

public static class Priklad
{
    public const string Popis = "NullReferenceException (referencni-datove-typy-rozsireni.md)";

    public static async Task Spustit()
    {
        Person? person = null;
        // Console.WriteLine(person.Name);   // NullReferenceException za běhu

        if (person is not null)
        {
            Console.WriteLine(person.Name);
        }
        Console.WriteLine(person?.Name ?? "neznámé");   // bezpečný přístup s výchozí hodnotou
    }
}
