// Ukázka z kapitoly „Datový typ String“, oddíl „Neměnnost typu String, StringBuilder“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad14;

public static class Priklad
{
    public const string Popis = "Neměnnost typu String, StringBuilder (README.md)";

    public static async Task Spustit()
    {
        var sb = new StringBuilder();
        for (int i = 1; i <= 5; i++)
        {
            sb.Append(i).Append(", ");
        }
        sb.Append("konec");
        string vysledek = sb.ToString();
        Console.WriteLine(vysledek);   // 1, 2, 3, 4, 5, konec
    }
}
