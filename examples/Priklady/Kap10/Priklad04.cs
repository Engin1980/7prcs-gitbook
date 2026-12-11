// Ukázka z kapitoly „Dědičnost“, oddíl „Volání konstruktoru předka“
// Zdroj: dedicnost-1.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap10.Priklad04;

class Zvire
{
    public string Jmeno { get; }

    public Zvire(string jmeno)
    {
        Jmeno = jmeno;
        Console.WriteLine("Konstruktor Zvire");
    }
}

class Pes : Zvire
{
    public string Plemeno { get; }

    public Pes(string jmeno, string plemeno) : base(jmeno)
    {
        Plemeno = plemeno;
        Console.WriteLine("Konstruktor Pes");
    }
}

public static class Priklad
{
    public const string Popis = "Volání konstruktoru předka (dedicnost-1.md)";

    public static async Task Spustit()
    {
        var rex = new Pes("Rex", "Vlčák");
        // Konstruktor Zvire
        // Konstruktor Pes
    }
}
