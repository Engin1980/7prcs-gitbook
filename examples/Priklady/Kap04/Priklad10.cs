// Ukázka z kapitoly „Datové typy v C#“, oddíl „Vlastnosti, getter a setter“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad10;

class Person
{
    public string Name { get; set; } = "";    // skryté pole vytvoří kompilátor
    public int Age { get; set; }
}

public static class Priklad
{
    public const string Popis = "Vlastnosti, getter a setter";

    public static async Task Spustit()
    {

    }
}
