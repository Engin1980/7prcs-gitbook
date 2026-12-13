// Ukázka z kapitoly „Rozhraní“, oddíl „Implementace rozhraní“
// Zdroj: rozhrani.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap11.Priklad01;   // rozhraní IPojmenovany z předchozí ukázky

namespace Kap11.Priklad02;

class Student : INamed
{
    public string Name { get; }

    public Student(string name)
    {
        Name = name;
    }

    public string Introduce() => $"Jsem student {Name}.";
}

class Teacher : INamed
{
    public string Name { get; }

    public Teacher(string name)
    {
        Name = name;
    }

    public string Introduce() => $"Jsem učitel {Name}.";
}

public static class Priklad
{
    public const string Popis = "Implementace rozhraní (rozhrani.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
