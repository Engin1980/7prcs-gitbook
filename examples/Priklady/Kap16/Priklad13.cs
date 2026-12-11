// Ukázka z kapitoly „Delegáti a události“, oddíl „Zachycení proměnných (closures)“
// Zdroj: techniky/delegati-a-udalosti/delegati-a-udalosti-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad13;

public static class Priklad
{
    public const string Popis = "Zachycení proměnných (closures) (delegati-a-udalosti-rozsireni.md)";

    public static async Task Spustit()
    {
        int pocitadlo = 0;
        Action zvys = () => pocitadlo++;

        zvys();
        zvys();
        Console.WriteLine(pocitadlo);   // 2, lambda změnila původní proměnnou
    }
}
