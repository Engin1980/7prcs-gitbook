// Ukázka z kapitoly „Datové typy v C#“, oddíl „Členové datových typů“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad07;

class Ucet
{
    private decimal zustatek;                    // pole

    public string Majitel { get; set; }          // vlastnost

    public Ucet(string majitel, decimal pocatek) // konstruktor
    {
        Majitel = majitel;
        zustatek = pocatek;
    }

    public void Vloz(decimal castka)             // metoda
    {
        if (castka > 0) zustatek += castka;
    }

    public decimal Zustatek => zustatek;         // vlastnost jen pro čtení

    public override string ToString() => $"{Majitel}: {zustatek} Kč";
}

public static class Priklad
{
    public const string Popis = "Členové datových typů (README.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
