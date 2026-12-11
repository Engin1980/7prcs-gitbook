// Ukázka z kapitoly „Práce se soubory“, oddíl „Abstraktní třída Stream a její odvozené typy“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad13;

public static class Priklad
{
    public const string Popis = "Abstraktní třída Stream a její odvozené typy (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        static void ZapisPozdrav(Stream cil)
        {
            using var zapis = new StreamWriter(cil, leaveOpen: true);
            zapis.Write("Ahoj");
        }

        using var soubor = File.Create("pozdrav.txt");
        ZapisPozdrav(soubor);
    }
}
