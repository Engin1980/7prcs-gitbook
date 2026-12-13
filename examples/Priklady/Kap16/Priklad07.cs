// Ukázka z kapitoly „Delegáti a události“, oddíl „Vestavěné delegáty Action a Func“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad07;

public static class Priklad
{
    public const string Popis = "Vestavěné delegáty Action a Func";

    public static async Task Spustit()
    {
        Action<string, int> repeat = (text, times) =>
        {
            for (int i = 0; i < times; i++) Console.Write(text);
            Console.WriteLine();
        };
        repeat("ab", 3);                                  // ababab

        Func<string, int, bool> isLonger = (text, length) => text.Length > length;
        Console.WriteLine(isLonger("Praha", 3));           // True

        Func<int, int> absolute = Math.Abs;         // lze přiřadit i pojmenovanou metodu
    }
}
