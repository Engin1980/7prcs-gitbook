// Ukázka z kapitoly „Polymorfismus“, oddíl „Virtuální volání metod a pozdní vazba“
// Zdroj: polymorfismus.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap12.Priklad04;

class Animal
{
    public virtual string Sound() => "...";
    public string Kind() => "Zvíře";           // nevirtuální
}

class Dog : Animal
{
    public override string Sound() => "Haf";
    public new string Kind() => "Pes";         // skrývá, nepřepisuje
}

public static class Priklad
{
    public const string Popis = "Virtuální volání metod a pozdní vazba (polymorfismus.md)";

    public static async Task Spustit()
    {
        Animal z = new Dog();
        Console.WriteLine(z.Sound());   // Haf, rozhoduje skutečný typ objektu
        Console.WriteLine(z.Kind());    // Zvíře, rozhoduje typ proměnné
    }
}
