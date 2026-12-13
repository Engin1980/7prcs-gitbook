// Ukázka z kapitoly „Asynchronní programování“, oddíl „Asynchronní metody v .NET knihovnách“
// Zdroj: techniky/asynchronni-programovani/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad11;

public static class Priklad
{
    public const string Popis = "Asynchronní metody v .NET knihovnách (README.md)";

    public static async Task Spustit()
    {
        File.WriteAllText("data.txt", "první řádek");

        string text = await File.ReadAllTextAsync("data.txt");
        Console.WriteLine(text.Length);
    }
}
