// Ukázka z kapitoly „Dědičnost“, oddíl „Abstraktní třídy a metody“
// Zdroj: dedicnost-1.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap10.Priklad06;

abstract class Tvar
{
    public string Nazev { get; set; } = "";

    public abstract double Obsah();                    // bez těla

    public void Vypis()
    {
        Console.WriteLine($"{Nazev}: {Obsah()}");
    }
}

class Obdelnik : Tvar
{
    public double A { get; set; }
    public double B { get; set; }

    public override double Obsah() => A * B;
}

public static class Priklad
{
    public const string Popis = "Abstraktní třídy a metody (dedicnost-1.md)";

    public static async Task Spustit()
    {
        // var t = new Tvar();   // chyba kompilace, abstraktní třídu nelze vytvořit
        var o = new Obdelnik { Nazev = "Obdélník", A = 3, B = 4 };
        o.Vypis();   // Obdélník: 12
    }
}
