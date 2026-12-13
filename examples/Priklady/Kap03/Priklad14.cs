// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Příkazy break a continue“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad14;

public static class Priklad
{
    public const string Popis = "Příkazy break a continue";

    public static async Task Spustit()
    {
        for (int i = 1; i <= 10; i++)
        {
            if (i % 2 == 0) continue;   // sudá čísla přeskočíme
            if (i > 7) break;           // cyklus ukončíme
            Console.WriteLine(i);       // 1, 3, 5, 7
        }
    }
}
