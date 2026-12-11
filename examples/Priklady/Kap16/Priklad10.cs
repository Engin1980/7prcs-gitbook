// Ukázka z kapitoly „Delegáti a události“, oddíl „EventHandler a EventHandler\<TEventArgs\>“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad10;

class TeplotaEventArgs : EventArgs
{
    public double Teplota { get; }
    public TeplotaEventArgs(double teplota) => Teplota = teplota;
}

class Teplomer2
{
    public event EventHandler<TeplotaEventArgs>? TeplotaZmenena;

    public void Zmer(double hodnota)
    {
        TeplotaZmenena?.Invoke(this, new TeplotaEventArgs(hodnota));
    }
}

public static class Priklad
{
    public const string Popis = "EventHandler a EventHandler<TEventArgs> (README.md)";

    public static async Task Spustit()
    {
        var t = new Teplomer2();
        t.TeplotaZmenena += (sender, e) => Console.WriteLine($"Nově {e.Teplota} °C");
        t.Zmer(22.5);   // Nově 22,5 °C
    }
}
