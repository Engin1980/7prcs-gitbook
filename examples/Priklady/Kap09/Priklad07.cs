// Ukázka z kapitoly „Datový typ DateTime“, oddíl „Parsování textu na datum a čas“
// Zdroj: datove-typy/datetime/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap09.Priklad07;

public static class Priklad
{
    public const string Popis = "Parsování textu na datum a čas (README.md)";

    public static async Task Spustit()
    {
        if (DateTime.TryParse("14.3.2025 9:30", out DateTime vysledek))
        {
            Console.WriteLine(vysledek.Month);   // 3
        }
        else
        {
            Console.WriteLine("Neplatné datum.");
        }
    }
}
