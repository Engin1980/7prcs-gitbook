// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Dynamická kolekce List\<T\>“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad03;

public static class Priklad
{
    public const string Popis = "Dynamická kolekce List<T> (README.md)";

    public static async Task Spustit()
    {
        var names = new List<string> { "Eva", "Jan" };

        names.Add("Petr");                       // přidání na konec
        names.Insert(0, "Anna");                 // vložení na pozici
        names.Remove("Jan");                     // odebrání prvku
        Console.WriteLine(names.Count);          // 3
        Console.WriteLine(names[0]);             // Anna
        Console.WriteLine(names.Contains("Eva")); // True
    }
}
