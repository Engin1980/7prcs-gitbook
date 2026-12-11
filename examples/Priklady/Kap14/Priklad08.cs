// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Operátor nameof“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad08;

public static class Priklad
{
    public const string Popis = "Operátor nameof (README.md)";

    public static async Task Spustit()
    {
        static void Pozdrav(string jmeno)
        {
            if (jmeno == null)
                throw new ArgumentNullException(nameof(jmeno));   // "jmeno"
        }
        Console.WriteLine(nameof(Console.WriteLine));   // WriteLine
    }
}
