// Ukázka z kapitoly „Datové typy v C#“, oddíl „Výčtové typy s příznaky (Flags)“
// Zdroj: datove-typy/datove-typy-v-c/datove-typy-v-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad19;

[Flags]
enum Prava
{
    Zadna = 0,
    Cteni = 1,
    Zapis = 2,
    Spusteni = 4
}

public static class Priklad
{
    public const string Popis = "Výčtové typy s příznaky (Flags) (datove-typy-v-c-rozsireni.md)";

    public static async Task Spustit()
    {
        Prava p = Prava.Cteni | Prava.Zapis;
        Console.WriteLine(p);                         // Cteni, Zapis
        Console.WriteLine(p.HasFlag(Prava.Zapis));    // True
        p &= ~Prava.Zapis;                            // odebrání příznaku
        Console.WriteLine(p);                         // Cteni
    }
}
