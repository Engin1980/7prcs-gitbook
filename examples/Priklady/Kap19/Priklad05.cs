// Ukázka z kapitoly „Práce se soubory“, oddíl „Třídy FileInfo a DirectoryInfo“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad05;

public static class Priklad
{
    public const string Popis = "Třídy FileInfo a DirectoryInfo (README.md)";

    public static async Task Spustit()
    {
        var info = new FileInfo("pozdrav.txt");

        if (info.Exists)
        {
            Console.WriteLine(info.Name);                 // pozdrav.txt
            Console.WriteLine(info.Length);               // velikost v bajtech
            Console.WriteLine(info.LastWriteTime);        // čas poslední změny
        }

        var slozka = new DirectoryInfo("data");
        Console.WriteLine(slozka.GetFiles().Length);      // počet souborů ve složce
    }
}
