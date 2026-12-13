// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Přidávání, odebírání a vyhledávání prvků“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad08;

public static class Priklad
{
    public const string Popis = "Přidávání, odebírání a vyhledávání prvků (README.md)";

    public static async Task Spustit()
    {
        var numbers = new List<int> { 5, 12, 8, 20, 3 };
        int firstGreater = numbers.Find(c => c > 10);            // 12
        List<int> greater = numbers.FindAll(c => c > 7);         // 12, 8, 20
        numbers.RemoveAll(c => c < 6);                         // odstraní 5 a 3
        Console.WriteLine(string.Join(",", numbers));          // 12,8,20
    }
}
