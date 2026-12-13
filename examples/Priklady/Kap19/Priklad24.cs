// Ukázka z kapitoly „Práce se soubory“, oddíl „IDisposable a IAsyncDisposable“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad24;

public static class Priklad
{
    public const string Popis = "IDisposable a IAsyncDisposable (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        await using var writer = new StreamWriter("log.txt");
        await writer.WriteLineAsync("Zpráva");
        // na konci bloku se zavolá DisposeAsync a data se dopíšou
    }
}
