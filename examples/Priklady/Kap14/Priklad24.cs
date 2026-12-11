// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Variance generických typů (in, out)“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad24;

public static class Priklad
{
    public const string Popis = "Variance generických typů (in, out) (README.md)";

    public static async Task Spustit()
    {
        IEnumerable<Pes> psi = new List<Pes>();
        IEnumerable<Zvire> zvirata = psi;     // kovariance, platí díky out T

        Action<Zvire> akce = z => Console.WriteLine(z);
        Action<Pes> akcePsa = akce;           // kontravariance, platí díky in T
    }
}
