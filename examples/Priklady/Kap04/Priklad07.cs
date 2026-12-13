// Ukázka z kapitoly „Datové typy v C#“, oddíl „Členové datových typů“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad07;

class Account
{
    private decimal balance;                    // pole

    public string Owner { get; set; }          // vlastnost

    public Account(string owner, decimal initial) // konstruktor
    {
        Owner = owner;
        balance = initial;
    }

    public void Deposit(decimal amount)             // metoda
    {
        if (amount > 0) balance += amount;
    }

    public decimal Balance => balance;         // vlastnost jen pro čtení

    public override string ToString() => $"{Owner}: {balance} Kč";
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
