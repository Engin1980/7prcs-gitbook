// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Primary constructors“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad37;

class ClassicPerson
{
    public string Name { get; }
    public int Age { get; }

    public ClassicPerson(string name, int age)
    {
        Name = name;
        Age = age;
    }
}

class Person(string name, int age)
{
    public string Name { get; } = name;
    public int Age { get; } = age;
}

public static class Priklad
{
    public const string Popis = "Primary constructors";

    public static async Task Spustit()
    {
        // před: klasický konstruktor

        // po: primární konstruktor
    }
}
