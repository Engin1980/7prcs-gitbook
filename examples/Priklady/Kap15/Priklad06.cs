// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Kolekce Dictionary\<TKey, TValue\>“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad06;

public static class Priklad
{
    public const string Popis = "Kolekce Dictionary<TKey, TValue> (README.md)";

    public static async Task Spustit()
    {
        var vek = new Dictionary<string, int>
        {
            ["Eva"] = 30,
            ["Jan"] = 25
        };

        vek["Petr"] = 41;                       // přidání nebo přepsání
        Console.WriteLine(vek["Eva"]);          // 30

        if (vek.TryGetValue("Anna", out int hodnota))
            Console.WriteLine(hodnota);
        else
            Console.WriteLine("Anna není ve slovníku.");

        foreach (KeyValuePair<string, int> dvojice in vek)
        {
            Console.WriteLine($"{dvojice.Key}: {dvojice.Value}");
        }
    }
}
