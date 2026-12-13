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
        Action<string> print = text => Console.WriteLine(text);
        print("Ahoj");

        Func<int, int, int> sum = (a, b) => a + b;
        Console.WriteLine(sum(2, 3));   // 5

        Func<double> random = () => Random.Shared.NextDouble();
    }
}
