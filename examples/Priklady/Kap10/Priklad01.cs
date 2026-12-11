// Ukázka z kapitoly „Dědičnost“, oddíl „Deklarace dědičnosti“
// Zdroj: dedicnost-1.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap10.Priklad01;

class Zvire
{
    public string Jmeno { get; set; } = "";

    public void Dycha()
    {
        Console.WriteLine($"{Jmeno} dýchá.");
    }
}

class Pes : Zvire
{
    public void Steka()
    {
        Console.WriteLine($"{Jmeno} štěká.");
    }
}

public static class Priklad
{
    public const string Popis = "Deklarace dědičnosti (dedicnost-1.md)";

    public static async Task Spustit()
    {
        var pes = new Pes { Jmeno = "Rex" };
        pes.Dycha();   // zděděná metoda
        pes.Steka();   // vlastní metoda
    }
}
