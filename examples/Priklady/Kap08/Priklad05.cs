// Ukázka z kapitoly „Datový typ String“, oddíl „Vyhledávání v řetězcích“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad05;

public static class Priklad
{
    public const string Popis = "Vyhledávání v řetězcích (README.md)";

    public static async Task Spustit()
    {
        string veta = "Programování v jazyce C#";
        Console.WriteLine(veta.Contains("jazyce"));     // True
        Console.WriteLine(veta.StartsWith("Prog"));     // True
        Console.WriteLine(veta.IndexOf("v"));           // 12
        Console.WriteLine(veta.IndexOf("Java"));        // -1, nenalezeno
    }
}
