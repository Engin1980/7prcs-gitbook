// Ukázka z kapitoly „Datové typy v C#“, oddíl „Výčtové typy s příznaky (Flags)“
// Zdroj: datove-typy/datove-typy-v-c/datove-typy-v-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad19;

[Flags]
enum Permissions
{
    None = 0,
    Read = 1,
    Write = 2,
    StartedAt = 4
}

public static class Priklad
{
    public const string Popis = "Výčtové typy s příznaky (Flags) (datove-typy-v-c-rozsireni.md)";

    public static async Task Spustit()
    {
        Permissions p = Permissions.Read | Permissions.Write;
        Console.WriteLine(p);                         // Read, Write
        Console.WriteLine(p.HasFlag(Permissions.Write));    // True
        p &= ~Permissions.Write;                            // odebrání příznaku
        Console.WriteLine(p);                         // Read
    }
}
