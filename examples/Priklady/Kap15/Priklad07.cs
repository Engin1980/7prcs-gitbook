// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Generické a negenerické kolekce“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad07;

public static class Priklad
{
    public const string Popis = "Generické a negenerické kolekce (README.md)";

    public static async Task Spustit()
    {
        // negenerická: ArrayList a = new ArrayList { 1, "text" };  // zbytečné riziko
        var seznam = new List<int> { 1, 2, 3 };    // typově bezpečné
        // seznam.Add("text");                      // chyba kompilace
    }
}
