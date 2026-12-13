// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Komentáře v C#“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad22;

public static class Priklad
{
    public const string Popis = "Komentáře v C#";

    public static async Task Spustit()
    {
        // Jednořádkový komentář
        int count = 5;   // komentář za příkazem

        /* Víceřádkový
           komentář */
    }
}
