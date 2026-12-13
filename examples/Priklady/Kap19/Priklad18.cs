// Ukázka z kapitoly „Práce se soubory“, oddíl „Práce s metadaty souborů“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad18;

public static class Priklad
{
    public const string Popis = "Práce s metadaty souborů (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        var info = new FileInfo("pozdrav.txt");
        Console.WriteLine(info.Length);                         // velikost v bajtech
        Console.WriteLine(info.CreationTime);                   // čas vytvoření
        Console.WriteLine(info.IsReadOnly);                     // jen pro čtení?
        Console.WriteLine(File.GetLastWriteTime("pozdrav.txt"));
    }
}
