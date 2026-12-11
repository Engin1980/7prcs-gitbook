// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Omezení generických typů (where)“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad23;

public static class Priklad
{
    public const string Popis = "Omezení generických typů (where) (README.md)";

    public static async Task Spustit()
    {
        static T Vetsi<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) >= 0 ? a : b;
        }

        Console.WriteLine(Vetsi(3, 7));          // 7
        Console.WriteLine(Vetsi("a", "b"));      // b
    }
}
