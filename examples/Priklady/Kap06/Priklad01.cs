// Ukázka z kapitoly „Referenční datové typy“, oddíl „Třída (class), objekt a instance“
// Zdroj: datove-typy/referencni-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap06.Priklad01;

class Osoba
{
    public string Jmeno { get; set; } = "";
    public int Vek { get; set; }

    public void Predstav()
    {
        Console.WriteLine($"Jmenuji se {Jmeno} a je mi {Vek} let.");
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
