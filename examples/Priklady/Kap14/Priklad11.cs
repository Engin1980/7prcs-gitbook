// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Operátor nameof“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad11;

public static class Priklad
{
    public const string Popis = "Operátor nameof (README.md)";

    public static async Task Spustit()
    {
        static void Greeting(string name)
        {
            if (name == null)
                throw new ArgumentNullException(nameof(name));   // "name"
        }
        Console.WriteLine(nameof(Console.WriteLine));   // WriteLine
    }
}
