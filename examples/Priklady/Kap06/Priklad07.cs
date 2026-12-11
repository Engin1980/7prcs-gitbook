// Ukázka z kapitoly „Referenční datové typy“, oddíl „Automatické vlastnosti“
// Zdroj: datove-typy/referencni-datove-typy/referencni-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap06.Priklad07;

class Produkt
{
    public string Nazev { get; set; } = "";          // výchozí hodnota
    public decimal Cena { get; private set; }        // zapisovat lze jen uvnitř třídy
    public int Id { get; }                           // jen pro čtení, nastaví se v konstruktoru

    public Produkt(int id, decimal cena)
    {
        Id = id;
        Cena = cena;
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
