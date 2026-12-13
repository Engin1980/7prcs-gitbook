// Ukázka z kapitoly „Delegáti a události“, oddíl „Zachycení proměnných (closures)“
// Zdroj: techniky/delegati-a-udalosti/delegati-a-udalosti-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad15;

public static class Priklad
{
    public const string Popis = "Zachycení proměnných (closures) (delegati-a-udalosti-rozsireni.md)";

    public static async Task Spustit()
    {
        var action = new List<Action>();
        for (int i = 0; i < 3; i++)
        {
            int copy = i;                        // vlastní proměnná pro každý průchod
            action.Add(() => Console.Write(copy + " "));
        }
        action.ForEach(a => a());   // 0 1 2 (bez kopie by se vypsalo 3 3 3)
    }
}
