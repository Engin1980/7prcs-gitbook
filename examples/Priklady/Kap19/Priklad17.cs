// Ukázka z kapitoly „Práce se soubory“, oddíl „FileSystemWatcher“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad17;

public static class Priklad
{
    public const string Popis = "FileSystemWatcher (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        using var sledovac = new FileSystemWatcher("data", "*.txt");
        sledovac.Created += (s, e) => Console.WriteLine($"Nový soubor: {e.Name}");
        sledovac.Changed += (s, e) => Console.WriteLine($"Změněn: {e.Name}");
        sledovac.EnableRaisingEvents = true;

        Console.ReadLine();    // program běží, dokud nestiskneme Enter
    }
}
