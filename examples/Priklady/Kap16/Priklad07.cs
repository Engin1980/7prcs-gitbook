// Ukázka z kapitoly „Delegáti a události“, oddíl „Predikát Predicate\<T\>“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad07;

public static class Priklad
{
    public const string Popis = "Predikát Predicate<T> (README.md)";

    public static async Task Spustit()
    {
        Predicate<int> jeSude = c => c % 2 == 0;
        Console.WriteLine(jeSude(4));   // True

        var cisla = new List<int> { 1, 2, 3, 4, 5, 6 };
        cisla.RemoveAll(jeSude);
        Console.WriteLine(string.Join(",", cisla));   // 1,3,5
    }
}
