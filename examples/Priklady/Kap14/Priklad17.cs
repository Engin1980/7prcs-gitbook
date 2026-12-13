// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Indexery“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad17;

class Weekly
{
    private readonly string[] days = { "Po", "Út", "St", "Čt", "Pá", "So", "Ne" };

    public string this[int index]
    {
        get => days[index];
        set => days[index] = value;
    }
}

public static class Priklad
{
    public const string Popis = "Indexery (README.md)";

    public static async Task Spustit()
    {
        var t = new Weekly();
        Console.WriteLine(t[2]);   // St
    }
}
