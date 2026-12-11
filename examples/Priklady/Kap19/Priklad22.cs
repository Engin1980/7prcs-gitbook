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
        static string BezpecnaCesta(string zakladni, string pozadovana)
        {
            string cela = Path.GetFullPath(Path.Combine(zakladni, pozadovana));
            if (!cela.StartsWith(Path.GetFullPath(zakladni)))
                throw new UnauthorizedAccessException("Cesta vede mimo povolenou složku.");
            return cela;
        }
    }
}
