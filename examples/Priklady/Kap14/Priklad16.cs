// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Object a collection initializers“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad16;

public static class Priklad
{
    public const string Popis = "Object a collection initializers (README.md)";

    public static async Task Spustit()
    {
        var person = new Person { Name = "Eva", Age = 30 };

        var numbers = new List<int> { 1, 2, 3 };
        var dictionary = new Dictionary<string, int>
        {
            ["jedna"] = 1,
            ["dva"] = 2
        };
    }
}
