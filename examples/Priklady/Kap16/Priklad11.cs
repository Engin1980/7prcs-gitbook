// Ukázka z kapitoly „Delegáti a události“, oddíl „EventHandler a EventHandler\<TEventArgs\>“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad11;

class TemperatureEventArgs : EventArgs
{
    public double Temperature { get; }
    public TemperatureEventArgs(double temperature) => Temperature = temperature;
}

class Thermometer2
{
    public event EventHandler<TemperatureEventArgs>? TemperatureChanged;

    public void Measure(double value)
    {
        TemperatureChanged?.Invoke(this, new TemperatureEventArgs(value));
    }
}

public static class Priklad
{
    public const string Popis = "EventHandler a EventHandler<TEventArgs> (README.md)";

    public static async Task Spustit()
    {
        var t = new Thermometer2();
        t.TemperatureChanged += (sender, e) => Console.WriteLine($"Nově {e.Temperature} °C");
        t.Measure(22.5);   // Nově 22,5 °C
    }
}
