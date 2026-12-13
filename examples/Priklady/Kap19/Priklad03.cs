// Ukázka z kapitoly „Práce se soubory“, oddíl „Třída Path“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad03;

public static class Priklad
{
    public const string Popis = "Třída Path (README.md)";

    public static async Task Spustit()
    {
        string path = Path.Combine("data", "zaznamy", "log.txt");
        Console.WriteLine(path);                                // data\zaznamy\log.txt

        Console.WriteLine(Path.GetFileName(path));              // log.txt
        Console.WriteLine(Path.GetExtension(path));             // .txt
        Console.WriteLine(Path.GetFileNameWithoutExtension(path)); // log
        Console.WriteLine(Path.GetDirectoryName(path));         // data\zaznamy
    }
}
