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
        string sentence = "Programování v jazyce C#";
        Console.WriteLine(sentence.Contains("jazyce"));     // True
        Console.WriteLine(sentence.StartsWith("Prog"));     // True
        Console.WriteLine(sentence.IndexOf("v"));           // 12
        Console.WriteLine(sentence.IndexOf("Java"));        // -1, nenalezeno
    }
}
