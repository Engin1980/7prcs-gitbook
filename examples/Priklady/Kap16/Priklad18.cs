// Ukázka z kapitoly „Delegáti a události“, oddíl „Odhlášení odběratelů a správa životního cyklu“
// Zdroj: techniky/delegati-a-udalosti/delegati-a-udalosti-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap16.Priklad09;   // třída Teplomer z předchozí ukázky

namespace Kap16.Priklad18;

class Window : IDisposable
{
    private readonly Thermometer thermometer;

    public Window(Thermometer thermometer)
    {
        this.thermometer = thermometer;
        thermometer.TemperatureChanged += React;      // přihlášení
    }

    private void React(double t) => Console.WriteLine(t);

    public void Dispose() => thermometer.TemperatureChanged -= React;   // odhlášení
}

public static class Priklad
{
    public const string Popis = "Odhlášení odběratelů a správa životního cyklu (delegati-a-udalosti-rozsireni.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tato ukázka obsahuje pouze deklarace typů, nic se nevypisuje.");
        return Task.CompletedTask;
    }
}
