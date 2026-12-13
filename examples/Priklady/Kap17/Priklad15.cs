// Ukázka z kapitoly „Asynchronní programování“, oddíl „SynchronizationContext“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad15;

public static class Priklad
{
    public const string Popis = "SynchronizationContext";

    public static async Task Spustit()
    {
        string text = await File.ReadAllTextAsync("data.txt").ConfigureAwait(false);
        // pokračování může běžet na jiném vlákně než původní kód
    }
}
