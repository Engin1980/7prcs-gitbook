// Ukázka z kapitoly „Práce se soubory“, oddíl „Vytváření a mazání souborů a adresářů“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad06;

public static class Priklad
{
    public const string Popis = "Vytváření a mazání souborů a adresářů (README.md)";

    public static async Task Spustit()
    {
        Directory.CreateDirectory("temp");
        File.WriteAllText(Path.Combine("temp", "a.txt"), "obsah");

        File.Delete(Path.Combine("temp", "a.txt"));
        Directory.Delete("temp");                          // prázdnou složku
        // Directory.Delete("temp", recursive: true);      // i s obsahem
    }
}
