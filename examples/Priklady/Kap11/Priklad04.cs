// Ukázka z kapitoly „Rozhraní“, oddíl „Vícenásobná implementace rozhraní“
// Zdroj: rozhrani.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap11.Priklad04;

interface IPlaticiNaVysku { void Leti(); }

interface IVyrobce { string Znacka { get; } }

class Dron : IPlaticiNaVysku, IVyrobce
{
    public string Znacka => "DJI";
    public void Leti() => Console.WriteLine("Dron letí.");
}

public static class Priklad
{
    public const string Popis = "Vícenásobná implementace rozhraní (rozhrani.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
