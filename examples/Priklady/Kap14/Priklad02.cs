// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Pojmenované a nepojmenované tuples“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad02;

public static class Priklad
{
    public const string Popis = "Pojmenované a nepojmenované tuples (README.md)";

    public static async Task Spustit()
    {
        (string Jmeno, int Vek) osoba = ("Eva", 30);
        Console.WriteLine($"{osoba.Jmeno} je stará {osoba.Vek} let.");

        static (int Min, int Max) NajdiExtremy(int[] cisla) =>
            (cisla.Min(), cisla.Max());

        var vysledek = NajdiExtremy(new[] { 4, 9, 2, 7 });
        Console.WriteLine($"{vysledek.Min} až {vysledek.Max}");   // 2 až 9
    }
}
