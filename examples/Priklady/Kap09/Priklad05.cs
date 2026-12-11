// Ukázka z kapitoly „Datový typ DateTime“, oddíl „Datový typ TimeSpan“
// Zdroj: datove-typy/datetime/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad05;

public static class Priklad
{
    public const string Popis = "Datový typ TimeSpan (README.md)";

    public static async Task Spustit()
    {
        var zacatek = new DateTime(2025, 3, 14, 8, 0, 0);
        var konec = new DateTime(2025, 3, 15, 10, 30, 0);

        TimeSpan rozdil = konec - zacatek;
        Console.WriteLine(rozdil);                  // 1.02:30:00
        Console.WriteLine(rozdil.Hours);            // 2, pouze složka hodin
        Console.WriteLine(rozdil.TotalHours);       // 26,5, celkový počet hodin

        DateTime pozdeji = zacatek + TimeSpan.FromMinutes(90);   // 9:30
    }
}
