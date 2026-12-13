// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Jmenné prostory (namespace)“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad17;

public static class Priklad
{
    public const string Popis = "Jmenné prostory (namespace)";

    public static async Task Spustit()
    {
        File.WriteAllText("data.txt", "ukázkový text");

        // bez using: plný název typu
        string text1 = System.IO.File.ReadAllText("data.txt");
    }
}
