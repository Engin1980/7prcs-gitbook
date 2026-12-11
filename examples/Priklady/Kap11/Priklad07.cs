// Ukázka z kapitoly „Rozhraní“, oddíl „Další možnosti“
// Zdroj: rozhrani.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap11.Priklad01;   // rozhraní IPojmenovany z předchozí ukázky

namespace Kap11.Priklad07;

interface IPozdrav
{
    string Jmeno { get; }
    string Pozdrav() => $"Ahoj, {Jmeno}!";   // výchozí implementace
}

interface IZamestnanec : IPojmenovany        // dědičnost rozhraní
{
    decimal Plat { get; }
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
