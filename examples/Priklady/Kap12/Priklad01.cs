// Ukázka z kapitoly „Polymorfismus“, oddíl „Polymorfismus prostřednictvím dědičnosti“
// Zdroj: polymorfismus.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap12.Priklad01;

abstract class Shape
{
    public abstract double Area();
}

class Circle : Shape
{
    public double Radius { get; init; }
    public override double Area() => Math.PI * Radius * Radius;
}

class Square : Shape
{
    public double A { get; init; }
    public override double Area() => A * A;
}

public static class Priklad
{
    public const string Popis = "Polymorfismus prostřednictvím dědičnosti (polymorfismus.md)";

    public static async Task Spustit()
    {
        Shape[] shapes = { new Circle { Radius = 1 }, new Square { A = 2 } };
        foreach (Shape t in shapes)
        {
            Console.WriteLine(t.Area());   // 3,14159..., 4
        }
    }
}
