// Ukázka z kapitoly „Datový typ DateTime“, oddíl „CultureInfo a lokalizace data a času“
// Zdroj: datove-typy/datetime/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad08;

public static class Priklad
{
    public const string Popis = "CultureInfo a lokalizace data a času (README.md)";

    public static async Task Spustit()
    {
        var d = new DateTime(2025, 3, 14);
        Console.WriteLine(d.ToString("D", new CultureInfo("cs-CZ")));   // pátek 14. března 2025
        Console.WriteLine(d.ToString("D", new CultureInfo("en-US")));   // Friday, March 14, 2025
        Console.WriteLine(d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }
}
