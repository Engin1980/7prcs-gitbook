// Ukázka z kapitoly „Hodnotové datové typy, struct“, oddíl „Value equality u struktur a záznamů“
// Zdroj: datove-typy/hodnotove-datove-typy/hodnotove-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap05.Priklad06;   // Point z dřívější ukázky

namespace Kap05.Priklad08;

public static class Priklad
{
    public const string Popis = "Value equality u struktur a záznamů (hodnotove-datove-typy-rozsireni.md)";

    public static async Task Spustit()
    {
        var a = new Point(1, 2);
        var b = new Point(1, 2);
        Console.WriteLine(a.Equals(b));   // True, stejné hodnoty
        // Console.WriteLine(a == b);     // chyba kompilace, operátor == není definován
    }
}
