// Ukázka z kapitoly „Práce se soubory“, oddíl „Zpracování velkých souborů a streamování dat“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad23;

public static class Priklad
{
    public const string Popis = "Zpracování velkých souborů a streamování dat (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        File.WriteAllLines("velky.log", new[] { "INFO start", "ERROR chyba 1", "ERROR chyba 2" });

        int pocet = 0;
        foreach (string radek in File.ReadLines("velky.log"))
        {
            if (radek.Contains("ERROR")) pocet++;
        }
        Console.WriteLine(pocet);
    }
}
