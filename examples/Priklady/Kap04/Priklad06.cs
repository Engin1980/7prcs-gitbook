// Ukázka z kapitoly „Datové typy v C#“, oddíl „Implicitní a explicitní konverze datových typů“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad06;

public static class Priklad
{
    public const string Popis = "Implicitní a explicitní konverze datových typů (README.md)";

    public static async Task Spustit()
    {
        int cele = 42;
        long dlouhe = cele;          // implicitní, bez ztráty
        double desetinne = cele;     // implicitní

        double pi = 3.99;
        int zkracene = (int)pi;      // explicitní, desetinná část se odřízne
        Console.WriteLine(zkracene); // 3

        // int chyba = pi;           // chyba kompilace, nutné přetypování
    }
}
