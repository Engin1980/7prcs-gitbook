// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Expression-bodied members“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad33;

class Circle
{
    private double _radius;

    public double Radius
    {
        get => _radius;                                   // výrazové tělo čtení
        set => _radius = value >= 0 ? value : 0;          // výrazové tělo zápisu s kontrolou
    }

    public double Area => Math.PI * Radius * Radius;
}

public static class Priklad
{
    public const string Popis = "Expression-bodied members";

    public static async Task Spustit()
    {
        var k = new Circle { Radius = -5 };
        Console.WriteLine(k.Radius);       // 0, záporný poloměr jsme nepřijali
    }
}
