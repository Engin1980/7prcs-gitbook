// Ukázka z kapitoly „Datové typy v C#“, oddíl „Deklarace a inicializace proměnných“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad02;

public static class Priklad
{
    public const string Popis = "Deklarace a inicializace proměnných (README.md)";

    public static async Task Spustit()
    {
        int count;                  // deklarace
        count = 3;                  // inicializace
        double price = 12.5;         // deklarace s inicializací
        var name = "Eva";          // typ string odvozen z hodnoty
        int x = 1, y = 2;           // více proměnných najednou
        // var neznamy;             // chyba kompilace, typ nelze odvodit
    }
}
