// Ukázka z kapitoly „Referenční datové typy“, oddíl „Automatické vlastnosti“
// Zdroj: datove-typy/referencni-datove-typy/referencni-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap06.Priklad07;

class Product
{
    public string Title { get; set; } = "";          // výchozí hodnota
    public decimal Price { get; private set; }        // zapisovat lze jen uvnitř třídy
    public int Id { get; }                           // jen pro čtení, nastaví se v konstruktoru

    public Product(int id, decimal price)
    {
        Id = id;
        Price = price;
    }
}

public static class Priklad
{
    public const string Popis = "Automatické vlastnosti (referencni-datove-typy-rozsireni.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
