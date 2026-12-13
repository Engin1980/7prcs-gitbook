// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Přetěžování operátorů, implicitní a explicitní typování“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad14;

readonly struct Temperature
{
    public double Celsius { get; }
    public Temperature(double c) { Celsius = c; }

    public static implicit operator Temperature(double c) => new(c);
    public static explicit operator double(Temperature t) => t.Celsius;
}

public static class Priklad
{
    public const string Popis = "Přetěžování operátorů, implicitní a explicitní typování (README.md)";

    public static async Task Spustit()
    {
        Temperature t = 21.5;           // implicitní konverze z double
        double d = (double)t;       // explicitní zpět
    }
}
