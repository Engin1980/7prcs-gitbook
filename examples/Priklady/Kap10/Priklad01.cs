// Ukázka z kapitoly „Dědičnost“, oddíl „Deklarace dědičnosti“
// Zdroj: dedicnost-1.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap10.Priklad01;

class Animal
{
    public string Name { get; set; } = "";

    public void Breathe()
    {
        Console.WriteLine($"{Name} dýchá.");
    }
}

class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine($"{Name} štěká.");
    }
}

public static class Priklad
{
    public const string Popis = "Deklarace dědičnosti (dedicnost-1.md)";

    public static async Task Spustit()
    {
        var dog = new Dog { Name = "Rex" };
        dog.Breathe();   // zděděná metoda
        dog.Bark();   // vlastní metoda
    }
}
