// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Variance generických typů (in, out)“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad30;

public static class Priklad
{
    public const string Popis = "Variance generických typů (in, out) (README.md)";

    public static async Task Spustit()
    {
        IEnumerable<Dog> dogs = new List<Dog>();
        IEnumerable<Animal> animals = dogs;     // kovariance, platí díky out T

        Action<Animal> action = z => Console.WriteLine(z);
        Action<Dog> dogAction = action;           // kontravariance, platí díky in T
    }
}
