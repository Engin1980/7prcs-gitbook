// Ukázka z kapitoly „Rozhraní“, oddíl „Další možnosti“
// Zdroj: rozhrani.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap11.Priklad01;   // rozhraní IPojmenovany z předchozí ukázky

namespace Kap11.Priklad07;

interface IGreeter
{
    string Name { get; }
    string Greeting() => $"Ahoj, {Name}!";   // výchozí implementace
}

interface IEmployee : INamed        // dědičnost rozhraní
{
    decimal Salary { get; }
}

public static class Priklad
{
    public const string Popis = "Další možnosti (rozhrani.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
