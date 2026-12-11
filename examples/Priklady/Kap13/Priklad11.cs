// Ukázka z kapitoly „Výjimky“, oddíl „Best practices při zpracování výjimek“
// Zdroj: techniky/vyjimky/vyjimky-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad11;

public static class Priklad
{
    public const string Popis = "Best practices při zpracování výjimek (vyjimky-rozsireni.md)";

    public static async Task Spustit()
    {
        File.WriteAllText("data.txt", "první řádek");

        using var soubor = new StreamReader("data.txt");   // soubor se uzavře i při výjimce
        string? radek = soubor.ReadLine();
    }
}
