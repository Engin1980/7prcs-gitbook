// Ukázka z kapitoly „Dědičnost“, oddíl „Abstraktní třídy a metody“
// Zdroj: dedicnost-1.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap10.Priklad06;

abstract class Shape
{
    public string Title { get; set; } = "";

    public abstract double Area();                    // bez těla

    public void Print()
    {
        Console.WriteLine($"{Title}: {Area()}");
    }
}

class Rectangle : Shape
{
    public double A { get; set; }
    public double B { get; set; }

    public override double Area() => A * B;
}

public static class Priklad
{
    public const string Popis = "Abstraktní třídy a metody (dedicnost-1.md)";

    public static async Task Spustit()
    {
        // var t = new Shape();   // chyba kompilace, abstraktní třídu nelze vytvořit
        var o = new Rectangle { Title = "Obdélník", A = 3, B = 4 };
        o.Print();   // Obdélník: 12
    }
}
