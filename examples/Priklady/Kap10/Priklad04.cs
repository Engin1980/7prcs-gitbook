// Ukázka z kapitoly „Dědičnost“, oddíl „Volání konstruktoru předka“
// Zdroj: dedicnost-1.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap10.Priklad04;

class Animal
{
    public string Name { get; }

    public Animal(string name)
    {
        Name = name;
        Console.WriteLine("Konstruktor Animal");
    }
}

class Dog : Animal
{
    public string Breed { get; }

    public Dog(string name, string breed) : base(name)
    {
        Breed = breed;
        Console.WriteLine("Konstruktor Dog");
    }
}

public static class Priklad
{
    public const string Popis = "Volání konstruktoru předka (dedicnost-1.md)";

    public static async Task Spustit()
    {
        var rex = new Dog("Rex", "Vlčák");
        // Konstruktor Animal
        // Konstruktor Dog
    }
}
