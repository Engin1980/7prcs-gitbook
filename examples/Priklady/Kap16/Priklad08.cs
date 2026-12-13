// Ukázka z kapitoly „Delegáti a události“, oddíl „Predikát Predicate\<T\>“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad08;

public static class Priklad
{
    public const string Popis = "Predikát Predicate<T> (README.md)";

    public static async Task Spustit()
    {
        Predicate<int> isEven = c => c % 2 == 0;
        Console.WriteLine(isEven(4));   // True

        var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
        numbers.RemoveAll(isEven);
        Console.WriteLine(string.Join(",", numbers));   // 1,3,5
    }
}
