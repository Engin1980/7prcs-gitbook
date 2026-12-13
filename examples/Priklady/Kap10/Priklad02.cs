// Ukázka z kapitoly „Dědičnost“, oddíl „Klíčové slovo base“
// Zdroj: dedicnost-1.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap10.Priklad02;

class Animal
{
    public virtual void Introduce()
    {
        Console.WriteLine("Jsem zvíře.");
    }
}

class Dog : Animal
{
    public override void Introduce()
    {
        base.Introduce();               // nejprve provede kód předka
        Console.WriteLine("A jsem pes.");
    }
}

public static class Priklad
{
    public const string Popis = "Klíčové slovo base (dedicnost-1.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
