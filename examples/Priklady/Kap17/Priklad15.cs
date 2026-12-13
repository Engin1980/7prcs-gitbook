// Ukázka z kapitoly „Asynchronní programování“, oddíl „Yield return a yield break – iterátory“
// Zdroj: techniky/asynchronni-programovani/asynchronni-programovani-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad15;

public static class Priklad
{
    public const string Popis = "Yield return a yield break – iterátory (asynchronni-programovani-rozsireni.md)";

    public static async Task Spustit()
    {
        static IEnumerable<int> Sude(int maximum)
        {
            for (int i = 0; i <= maximum; i += 2)
            {
                yield return i;
            }
        }

        foreach (int c in Sude(10))
        {
            Console.Write(c + " ");   // 0 2 4 6 8 10
        }

        static IEnumerable<string> PrvniDva(IEnumerable<string> source)
        {
            int count = 0;
            foreach (string s in source)
            {
                if (count++ == 2) yield break;
                yield return s;
            }
        }
    }
}
