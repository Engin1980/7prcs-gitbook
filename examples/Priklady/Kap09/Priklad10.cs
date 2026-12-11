// Ukázka z kapitoly „Datový typ DateTime“, oddíl „UTC a lokální čas“
// Zdroj: datove-typy/datetime/datetime-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad10;

public static class Priklad
{
    public const string Popis = "UTC a lokální čas (datetime-rozsireni.md)";

    public static async Task Spustit()
    {
        DateTime utc = DateTime.UtcNow;
        DateTime mistni = utc.ToLocalTime();

        Console.WriteLine(utc.ToString("HH:mm"));      // např. 08:30
        Console.WriteLine(mistni.ToString("HH:mm"));   // např. 09:30 (v zimě v ČR)
    }
}
