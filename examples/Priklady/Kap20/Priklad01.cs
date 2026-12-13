// Ukázka z kapitoly „Lambda výrazy“, oddíl „Syntaxe lambda výrazů“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap20.Priklad01;

public static class Priklad
{
    public const string Popis = "Syntaxe lambda výrazů";

    public static async Task Spustit()
    {
        Func<int, int> doubleIt = x => x * 2;

        int result = doubleIt(5);   // 10
    }
}
