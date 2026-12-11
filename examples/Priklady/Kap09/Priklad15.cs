// Ukázka z kapitoly „Datový typ DateTime“, oddíl „Přesnost a omezení reprezentace času“
// Zdroj: datove-typy/datetime/datetime-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad15;

public static class Priklad
{
    public const string Popis = "Přesnost a omezení reprezentace času (datetime-rozsireni.md)";

    public static async Task Spustit()
    {
        var sw = Stopwatch.StartNew();
        Thread.Sleep(50);
        sw.Stop();
        Console.WriteLine(sw.ElapsedMilliseconds);   // přibližně 50
    }
}
