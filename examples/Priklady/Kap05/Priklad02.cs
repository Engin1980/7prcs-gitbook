// Ukázka z kapitoly „Hodnotové datové typy, struct“, oddíl „Nullable hodnotové typy“
// Zdroj: datove-typy/hodnotove-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap05.Priklad02;

public static class Priklad
{
    public const string Popis = "Nullable hodnotové typy (README.md)";

    public static async Task Spustit()
    {
        int? vek = null;
        Console.WriteLine(vek.HasValue);   // False

        vek = 25;
        Console.WriteLine(vek.HasValue);   // True
        Console.WriteLine(vek.Value);      // 25

        int hodnota = vek ?? 0;            // 25, při null by se použila 0
        bool? souhlas = null;              // tři stavy: true, false, null
    }
}
