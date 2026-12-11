// Ukázka z kapitoly „Delegáti a události“, oddíl „Přihlášení a odhlášení odběratele události“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap16.Priklad08;   // Teplomer z dřívější ukázky

namespace Kap16.Priklad09;

public static class Priklad
{
    public const string Popis = "Přihlášení a odhlášení odběratele události (README.md)";

    public static async Task Spustit()
    {
        var teplomer = new Teplomer();

        void Reaguj(double t) => Console.WriteLine($"Teplota je {t} °C");

        teplomer.TeplotaZmenena += Reaguj;
        teplomer.TeplotaZmenena += t =>
        {
            if (t > 30) Console.WriteLine("Pozor, horko!");
        };

        teplomer.Teplota = 25;   // Teplota je 25 °C
        teplomer.Teplota = 35;   // Teplota je 35 °C, Pozor, horko!

        teplomer.TeplotaZmenena -= Reaguj;
        teplomer.Teplota = 20;   // reaguje už jen druhý odběratel
    }
}
