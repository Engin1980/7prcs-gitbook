// Ukázka z kapitoly „Polymorfismus“, oddíl „Polymorfismus prostřednictvím dědičnosti“
// Zdroj: polymorfismus.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap12.Priklad01;

abstract class Tvar
{
    public abstract double Obsah();
}

class Kruh : Tvar
{
    public double R { get; init; }
    public override double Obsah() => Math.PI * R * R;
}

class Ctverec : Tvar
{
    public double A { get; init; }
    public override double Obsah() => A * A;
}

public static class Priklad
{
    public const string Popis = "Polymorfismus prostřednictvím dědičnosti (polymorfismus.md)";

    public static async Task Spustit()
    {
        Tvar[] tvary = { new Kruh { R = 1 }, new Ctverec { A = 2 } };
        foreach (Tvar t in tvary)
        {
            Console.WriteLine(t.Obsah());   // 3,14159..., 4
        }
    }
}
