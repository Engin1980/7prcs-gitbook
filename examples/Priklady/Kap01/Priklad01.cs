// Ukázka z kapitoly „Představení .NET“, oddíl „C# jako hlavní programovací jazyk platformy“
// Zdroj: basics/predstaveni-.net/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap01.Priklad01;

public static class Priklad
{
    public const string Popis = "C# jako hlavní programovací jazyk platformy (README.md)";

    public static async Task Spustit()
    {
        Console.WriteLine("Ahoj, světe");
    }
}
