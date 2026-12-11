// Ukázka z kapitoly „Rozhraní“, oddíl „Deklarace rozhraní“
// Zdroj: rozhrani.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap11.Priklad01;

interface IPojmenovany
{
    string Jmeno { get; }
    string Predstav();
}

public static class Priklad
{
    public const string Popis = "Deklarace rozhraní (rozhrani.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
