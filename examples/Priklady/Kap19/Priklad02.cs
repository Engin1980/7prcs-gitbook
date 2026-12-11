// Ukázka z kapitoly „Práce se soubory“, oddíl „Třída File“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad02;

public static class Priklad
{
    public const string Popis = "Třída File (README.md)";

    public static async Task Spustit()
    {
        File.WriteAllText("pozdrav.txt", "Ahoj, světe");           // vytvoří / přepíše
        string text = File.ReadAllText("pozdrav.txt");
        Console.WriteLine(text);                                     // Ahoj, světe

        File.AppendAllText("pozdrav.txt", "\nDruhý řádek");          // přidá na konec
        Console.WriteLine(File.Exists("pozdrav.txt"));               // True
    }
}
