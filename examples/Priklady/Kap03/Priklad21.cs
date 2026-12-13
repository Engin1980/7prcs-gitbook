// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Jmenné prostory (namespace)“
// Zdroj: basics/jazyk-c.md
using ClockTimer = System.Timers.Timer;   // alias pro typ
using static System.Math;                 // statické členy bez názvu třídy

namespace Kap03.Priklad21;

public static class Priklad
{
    public const string Popis = "Jmenné prostory (namespace) (jazyk-c.md)";

    public static async Task Spustit()
    {
        var t = new ClockTimer(1000);
        Console.WriteLine(Sqrt(16));            // 4, místo Math.Sqrt(16)
    }
}
