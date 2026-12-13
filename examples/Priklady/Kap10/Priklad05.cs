// Ukázka z kapitoly „Dědičnost“, oddíl „Virtuální metody a přepisování“
// Zdroj: dedicnost-1.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap10.Priklad05;

class Animal
{
    public virtual string Sound() => "...";
}

class Dog : Animal
{
    public override string Sound() => "Haf";
}

class Cat : Animal
{
    public override string Sound() => "Mňau";
}

public static class Priklad
{
    public const string Popis = "Virtuální metody a přepisování (dedicnost-1.md)";

    public static async Task Spustit()
    {
        Animal[] animals = { new Dog(), new Cat(), new Animal() };
        foreach (Animal z in animals)
        {
            Console.WriteLine(z.Sound());   // Haf, Mňau, ...
        }
    }
}
