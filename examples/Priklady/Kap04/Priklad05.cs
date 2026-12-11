// Ukázka z kapitoly „Datové typy v C#“, oddíl „Rozsah a přesnost datových typů“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad05;

public static class Priklad
{
    public const string Popis = "Rozsah a přesnost datových typů (README.md)";

    public static async Task Spustit()
    {
        int velke = int.MaxValue;
        velke++;
        Console.WriteLine(velke);   // -2147483648, přetečení bez ohlášení chyby
    }
}
