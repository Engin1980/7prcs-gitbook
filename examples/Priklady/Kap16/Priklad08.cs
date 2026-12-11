// Ukázka z kapitoly „Delegáti a události“, oddíl „Deklarace události“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad08;

class Teplomer
{
    public event Action<double>? TeplotaZmenena;

    private double teplota;

    public double Teplota
    {
        get => teplota;
        set
        {
            teplota = value;
            TeplotaZmenena?.Invoke(teplota);   // vyvolání události
        }
    }
}

public static class Priklad
{
    public const string Popis = "Deklarace události (README.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
