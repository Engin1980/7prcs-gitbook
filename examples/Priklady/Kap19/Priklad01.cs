// Ukázka z kapitoly „Práce se soubory“, oddíl „Jmenné prostory (namespace)“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using System.IO;

namespace Kap19.Priklad01;

public static class Priklad
{
    public const string Popis = "Jmenné prostory (namespace) (README.md)";

    public static async Task Spustit()
    {
        string text = File.ReadAllText("data.txt");   // místo System.IO.File.ReadAllText
    }
}
