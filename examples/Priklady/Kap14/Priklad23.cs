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
        static T Greater<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) >= 0 ? a : b;
        }

        Console.WriteLine(Greater(3, 7));          // 7
        Console.WriteLine(Greater("a", "b"));      // b
    }
}
