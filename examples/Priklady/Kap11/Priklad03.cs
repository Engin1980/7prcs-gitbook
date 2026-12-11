// Ukázka z kapitoly „Rozhraní“, oddíl „Použití rozhraní“
// Zdroj: rozhrani.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap11.Priklad02;   // Student z dřívější ukázky
using Kap11.Priklad01;   // IPojmenovany z dřívější ukázky

namespace Kap11.Priklad03;

public static class Priklad
{
    public const string Popis = "Použití rozhraní (rozhrani.md)";

    public static async Task Spustit()
    {
        static void Pozdrav(IPojmenovany osoba)
        {
            Console.WriteLine(osoba.Predstav());
        }

        IPojmenovany a = new Student("Eva");
        IPojmenovany b = new Ucitel("Jan");

        Pozdrav(a);   // Jsem student Eva.
        Pozdrav(b);   // Jsem učitel Jan.
    }
}
