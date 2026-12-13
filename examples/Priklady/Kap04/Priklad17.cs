// Ukázka z kapitoly „Datové typy v C#“, oddíl „Konstantní a readonly členy“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad17;

class Settings
{
    public const int MaxAttempts = 3;                              // hodnota známá při překladu
    public static readonly DateTime StartedAt = DateTime.Now;     // hodnota určená za běhu
    public static readonly string[] Days = { "Po", "Út", "St" };  // objekt nelze dát do const
}

public static class Priklad
{
    public const string Popis = "Konstantní a readonly členy";

    public static async Task Spustit()
    {
        Console.WriteLine(Settings.MaxAttempts);   // 3
        Console.WriteLine(Settings.StartedAt);    // čas prvního použití třídy
    }
}
