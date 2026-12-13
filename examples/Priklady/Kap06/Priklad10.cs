// Ukázka z kapitoly „Referenční datové typy“, oddíl „Vnořené třídy“
// Zdroj: datove-typy/referencni-datove-typy/referencni-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap06.Priklad10;

class Order
{
    private class Item
    {
        public string Title { get; set; } = "";
        public int Count { get; set; }
    }

    private readonly List<Item> items = new();

    public void Add(string title, int count) =>
        items.Add(new Item { Title = title, Count = count });

    public int TotalCount() => items.Sum(p => p.Count);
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
