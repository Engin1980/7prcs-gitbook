// Ukázka z kapitoly „Referenční datové typy“, oddíl „Reference a práce s referencemi“
// Zdroj: datove-typy/referencni-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap06.Priklad01;   // Osoba z dřívější ukázky

namespace Kap06.Priklad04;

public static class Priklad
{
    public const string Popis = "Reference a práce s referencemi (README.md)";

    public static async Task Spustit()
    {
        var a = new Osoba { Jmeno = "Eva", Vek = 31 };   // objekt z předchozí ukázky (po změně na 31)

        static void Zestarni(Osoba o)
        {
            o.Vek++;                          // změna objektu se projeví venku
            o = new Osoba { Vek = 99 };       // změna lokálního odkazu se nepromítne
        }

        Zestarni(a);
        Console.WriteLine(a.Vek);   // 32
    }
}
