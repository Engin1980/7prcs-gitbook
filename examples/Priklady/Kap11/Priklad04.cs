// Ukázka z kapitoly „Rozhraní“, oddíl „Vícenásobná implementace rozhraní“
// Zdroj: rozhrani.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap11.Priklad04;

interface IFlyer { void Fly(); }

interface IManufacturer { string Brand { get; } }

class Drone : IFlyer, IManufacturer
{
    public string Brand => "DJI";
    public void Fly() => Console.WriteLine("Dron letí.");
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
