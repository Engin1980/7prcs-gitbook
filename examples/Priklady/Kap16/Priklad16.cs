// Ukázka z kapitoly „Delegáti a události“, oddíl „Vlastní typy argumentů událostí“
// Zdroj: techniky/delegati-a-udalosti/delegati-a-udalosti-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad16;

class OrderEventArgs : EventArgs
{
    public int Number { get; }
    public decimal Amount { get; }

    public OrderEventArgs(int number, decimal amount)
    {
        Number = number;
        Amount = amount;
    }
}

class Eshop
{
    public event EventHandler<OrderEventArgs>? OrderReceived;

    protected virtual void OnOrderReceived(OrderEventArgs e) =>
        OrderReceived?.Invoke(this, e);

    public void Accept(int number, decimal amount) =>
        OnOrderReceived(new OrderEventArgs(number, amount));
}

public static class Priklad
{
    public const string Popis = "Vlastní typy argumentů událostí (delegati-a-udalosti-rozsireni.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
