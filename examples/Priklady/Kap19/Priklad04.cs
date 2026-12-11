// Ukázka z kapitoly „Práce se soubory“, oddíl „Třída Path“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad04;

public static class Priklad
{
    public const string Popis = "Třída Path (README.md)";

    public static async Task Spustit()
    {
        string cesta = Path.Combine("data", "zaznamy", "log.txt");
        Console.WriteLine(cesta);                                // data\zaznamy\log.txt

        Console.WriteLine(Path.GetFileName(cesta));              // log.txt
        Console.WriteLine(Path.GetExtension(cesta));             // .txt
        Console.WriteLine(Path.GetFileNameWithoutExtension(cesta)); // log
        Console.WriteLine(Path.GetDirectoryName(cesta));         // data\zaznamy
    }
}
