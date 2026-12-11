// Ukázka z kapitoly „Datový typ String“, oddíl „Interpolace, raw a verbatim řetězce“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad09;

public static class Priklad
{
    public const string Popis = "Interpolace, raw a verbatim řetězce (README.md)";

    public static async Task Spustit()
    {
        string jmeno = "Eva";
        int vek = 30;
        Console.WriteLine($"{jmeno} má {vek} let, za rok {vek + 1}.");
    }
}
