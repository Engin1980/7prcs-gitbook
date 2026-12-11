// Ukázka z kapitoly „Referenční datové typy“, oddíl „Vnořené třídy“
// Zdroj: datove-typy/referencni-datove-typy/referencni-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap06.Priklad09;

class Objednavka
{
    private class Polozka
    {
        public string Nazev { get; set; } = "";
        public int Pocet { get; set; }
    }

    private readonly List<Polozka> polozky = new();

    public void Pridej(string nazev, int pocet) =>
        polozky.Add(new Polozka { Nazev = nazev, Pocet = pocet });

    public int CelkemKusu() => polozky.Sum(p => p.Pocet);
}

public static class Priklad
{
    public const string Popis = "Vnořené třídy (referencni-datove-typy-rozsireni.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
