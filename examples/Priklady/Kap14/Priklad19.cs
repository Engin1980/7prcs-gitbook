// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „is a switch expressions“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad19;

public static class Priklad
{
    public const string Popis = "is a switch expressions (README.md)";

    public static async Task Spustit()
    {
        static string Description(object o) => o switch
        {
            int n when n < 0 => "záporné číslo",
            int n => $"číslo {n}",
            string s => $"text délky {s.Length}",
            null => "nic",
            _ => "něco jiného"
        };

        Console.WriteLine(Description(-5));        // záporné číslo
        Console.WriteLine(Description("Ahoj"));    // text délky 4
    }
}
