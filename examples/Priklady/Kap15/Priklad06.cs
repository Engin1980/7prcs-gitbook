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
        var age = new Dictionary<string, int>
        {
            ["Eva"] = 30,
            ["Jan"] = 25
        };

        age["Petr"] = 41;                       // přidání nebo přepsání
        Console.WriteLine(age["Eva"]);          // 30

        if (age.TryGetValue("Anna", out int value))
            Console.WriteLine(value);
        else
            Console.WriteLine("Anna není ve slovníku.");

        foreach (KeyValuePair<string, int> pair in age)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
    }
}
