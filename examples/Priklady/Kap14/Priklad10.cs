// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Operátor null-forgiving (!)“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad10;

public static class Priklad
{
    public const string Popis = "Operátor null-forgiving (!) (README.md)";

    public static async Task Spustit()
    {
        string? input = Console.ReadLine();
        int length = input!.Length;   // slibujeme kompilátoru, že vstup není null
    }
}
