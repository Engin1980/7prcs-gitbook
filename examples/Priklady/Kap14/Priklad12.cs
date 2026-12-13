// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Operátor typeof a GetType()“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad12;

public static class Priklad
{
    public const string Popis = "Operátor typeof a GetType() (README.md)";

    public static async Task Spustit()
    {
        object o = "text";
        Console.WriteLine(typeof(string));        // System.String
        Console.WriteLine(o.GetType());           // System.String, skutečný typ objektu
        Console.WriteLine(o.GetType() == typeof(string));   // True
        Console.WriteLine(o.GetType().Name);      // String
    }
}
