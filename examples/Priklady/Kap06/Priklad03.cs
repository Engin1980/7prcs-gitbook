// Ukázka z kapitoly „Referenční datové typy“, oddíl „Reference a práce s referencemi“
// Zdroj: datove-typy/referencni-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap06.Priklad01;   // Osoba z dřívější ukázky

namespace Kap06.Priklad03;

public static class Priklad
{
    public const string Popis = "Reference a práce s referencemi (README.md)";

    public static async Task Spustit()
    {
        var a = new Osoba { Jmeno = "Eva", Vek = 30 };
        var b = a;               // b ukazuje na stejný objekt
        b.Vek = 31;

        Console.WriteLine(a.Vek);   // 31, objekt je jediný

        b = new Osoba { Jmeno = "Jan", Vek = 25 };   // b nyní ukazuje na jiný objekt
        Console.WriteLine(a.Jmeno);   // Eva, původní objekt zůstal beze změny
    }
}
