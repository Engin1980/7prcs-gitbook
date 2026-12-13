// Ukázka z kapitoly „Records“, oddíl „record struct a record class“
// Zdroj: datove-typy/record.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap07.Priklad04;

public record class Person(string Name);              // stejné jako record Person(...)

public readonly record struct Point(int X, int Y);      // hodnotový, neměnný

public static class Priklad
{
    public const string Popis = "record struct a record class (record.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
