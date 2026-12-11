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
        var jmena = new List<string> { "Eva", "Jan" };

        jmena.Add("Petr");                       // přidání na konec
        jmena.Insert(0, "Anna");                 // vložení na pozici
        jmena.Remove("Jan");                     // odebrání prvku
        Console.WriteLine(jmena.Count);          // 3
        Console.WriteLine(jmena[0]);             // Anna
        Console.WriteLine(jmena.Contains("Eva")); // True
    }
}
