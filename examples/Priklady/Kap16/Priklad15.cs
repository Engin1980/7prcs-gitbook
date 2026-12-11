// Ukázka z kapitoly „Delegáti a události“, oddíl „Vlastní typy argumentů událostí“
// Zdroj: techniky/delegati-a-udalosti/delegati-a-udalosti-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad15;

class ObjednavkaEventArgs : EventArgs
{
    public int Cislo { get; }
    public decimal Castka { get; }

    public ObjednavkaEventArgs(int cislo, decimal castka)
    {
        Cislo = cislo;
        Castka = castka;
    }
}

class Eshop
{
    public event EventHandler<ObjednavkaEventArgs>? ObjednavkaPrijata;

    protected virtual void OnObjednavkaPrijata(ObjednavkaEventArgs e) =>
        ObjednavkaPrijata?.Invoke(this, e);

    public void Prijmi(int cislo, decimal castka) =>
        OnObjednavkaPrijata(new ObjednavkaEventArgs(cislo, castka));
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
