// Ukázka z kapitoly „Referenční datové typy“, oddíl „Reference a práce s referencemi“
// Zdroj: datove-typy/referencni-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap06.Priklad01;   // Person z dřívější ukázky

namespace Kap06.Priklad04;

public static class Priklad
{
    public const string Popis = "Reference a práce s referencemi (README.md)";

    public static async Task Spustit()
    {
        var a = new Person { Name = "Eva", Age = 31 };   // objekt z předchozí ukázky (po změně na 31)

        static void AgeUp(Person o)
        {
            o.Age++;                          // změna objektu se projeví venku
            o = new Person { Age = 99 };       // změna lokálního odkazu se nepromítne
        }

        AgeUp(a);
        Console.WriteLine(a.Age);   // 32
    }
}
