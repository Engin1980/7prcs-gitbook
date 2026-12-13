// Ukázka z kapitoly „Práce se soubory“, oddíl „Bezpečnost při práci se soubory“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad22;

public static class Priklad
{
    public const string Popis = "Bezpečnost při práci se soubory (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        static string SafePath(string baseDir, string requested)
        {
            string full = Path.GetFullPath(Path.Combine(baseDir, requested));
            if (!full.StartsWith(Path.GetFullPath(baseDir)))
                throw new UnauthorizedAccessException("Cesta vede mimo povolenou složku.");
            return full;
        }
    }
}
