// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Přetěžování operátorů, implicitní a explicitní typování“
// Zdroj: techniky/specificke-konstrukce-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad11;

readonly struct Teplota
{
    public double Celsius { get; }
    public Teplota(double c) { Celsius = c; }

    public static implicit operator Teplota(double c) => new(c);
    public static explicit operator double(Teplota t) => t.Celsius;
}

public static class Priklad
{
    public const string Popis = "Přetěžování operátorů, implicitní a explicitní typování (README.md)";

    public static async Task Spustit()
    {
        Teplota t = 21.5;           // implicitní konverze z double
        double d = (double)t;       // explicitní zpět
    }
}
