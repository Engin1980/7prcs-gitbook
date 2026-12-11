// Ukázka z kapitoly „Práce se soubory“, oddíl „Třída Directory“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad03;

public static class Priklad
{
    public const string Popis = "Třída Directory (README.md)";

    public static async Task Spustit()
    {
        Directory.CreateDirectory("data");                       // nic se nestane, pokud už existuje

        foreach (string soubor in Directory.GetFiles("data", "*.txt"))
        {
            Console.WriteLine(soubor);
        }
    }
}
