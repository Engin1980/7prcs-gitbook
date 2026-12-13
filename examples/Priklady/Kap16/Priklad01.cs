// Ukázka z kapitoly „Delegáti a události“, oddíl „Deklarace delegáta“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad01;

delegate int Operation(int a, int b);

public static class Priklad
{
    public const string Popis = "Deklarace delegáta (README.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
