// Ukázka z kapitoly „Práce se soubory“, oddíl „Práce s cestami, relativními a absolutními adresami“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad18;

public static class Priklad
{
    public const string Popis = "Práce s cestami, relativními a absolutními adresami (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        Console.WriteLine(Path.GetFullPath("data.txt"));
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string nastaveni = Path.Combine(appData, "MojeAplikace", "nastaveni.json");
        Console.WriteLine(nastaveni);
    }
}
