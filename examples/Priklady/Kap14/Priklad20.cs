// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „is a switch expressions“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad20;

public static class Priklad
{
    public const string Popis = "is a switch expressions (README.md)";

    public static async Task Spustit()
    {
        static string Znamka(int body) => body switch
        {
            >= 90 => "A",
            >= 75 => "B",
            >= 50 => "C",
            _ => "F"
        };
    }
}
