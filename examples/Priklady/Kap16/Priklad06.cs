// Ukázka z kapitoly „Delegáti a události“, oddíl „Vestavěné delegáty Action a Func“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad06;

public static class Priklad
{
    public const string Popis = "Vestavěné delegáty Action a Func (README.md)";

    public static async Task Spustit()
    {
        Action<string> vypis = text => Console.WriteLine(text);
        vypis("Ahoj");

        Func<int, int, int> soucet = (a, b) => a + b;
        Console.WriteLine(soucet(2, 3));   // 5

        Func<double> nahodne = () => Random.Shared.NextDouble();
    }
}
