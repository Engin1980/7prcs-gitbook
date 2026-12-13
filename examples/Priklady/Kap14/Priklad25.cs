// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Operátor is not“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad25;

public static class Priklad
{
    public const string Popis = "Operátor is not (README.md)";

    public static async Task Spustit()
    {
        var person = new { Name = "Eva" };
        object o = 5;

        if (person is not null)
        {
            Console.WriteLine(person.Name);
        }
        if (o is not string)
        {
            Console.WriteLine("Není to text.");
        }
    }
}
