// Ukázka z kapitoly „Referenční datové typy“, oddíl „Třída (class), objekt a instance“
// Zdroj: datove-typy/referencni-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap06.Priklad01;

class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; }

    public void Introduce()
    {
        Console.WriteLine($"Jmenuji se {Name} a je mi {Age} let.");
    }
}

public static class Priklad
{
    public const string Popis = "Třída (class), objekt a instance (README.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
