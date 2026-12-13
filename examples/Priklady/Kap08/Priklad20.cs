// Ukázka z kapitoly „Datový typ String“, oddíl „CultureInfo a lokalizace textu“
// Zdroj: datove-typy/string/string-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad20;

public static class Priklad
{
    public const string Popis = "CultureInfo a lokalizace textu (string-rozsireni.md)";

    public static async Task Spustit()
    {
        double number = 1234.56;
        var cs = new CultureInfo("cs-CZ");
        var en = new CultureInfo("en-US");

        Console.WriteLine(number.ToString("N2", cs));                       // 1 234,56
        Console.WriteLine(number.ToString("N2", en));                       // 1,234.56
        Console.WriteLine(number.ToString(CultureInfo.InvariantCulture));   // 1234.56

        double back = double.Parse("1234.56", CultureInfo.InvariantCulture);
    }
}
