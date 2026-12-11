// Ukázka z kapitoly „Práce se soubory“, oddíl „MemoryStream“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad14;

public static class Priklad
{
    public const string Popis = "MemoryStream (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        using var pamet = new MemoryStream();
        using (var zapis = new StreamWriter(pamet, leaveOpen: true))
        {
            zapis.Write("Text v paměti");
        }

        pamet.Position = 0;                            // přetočíme na začátek
        using var cteni = new StreamReader(pamet);
        Console.WriteLine(cteni.ReadToEnd());          // Text v paměti
    }
}
