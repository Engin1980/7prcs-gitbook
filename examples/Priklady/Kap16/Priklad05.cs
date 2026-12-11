// Ukázka z kapitoly „Delegáti a události“, oddíl „Multicast delegáti“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad05;

public static class Priklad
{
    public const string Popis = "Multicast delegáti (README.md)";

    public static async Task Spustit()
    {
        Action oznameni = null!;
        oznameni += () => Console.WriteLine("První");
        oznameni += () => Console.WriteLine("Druhý");
        oznameni += () => Console.WriteLine("Třetí");

        oznameni();   // První, Druhý, Třetí
    }
}
