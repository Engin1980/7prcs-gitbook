// Ukázka z kapitoly „Delegáti a události“, oddíl „Vztah mezi delegátem a událostí“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad11;

class Vydavatel
{
    public Action? Delegat;          // zvenčí lze zavolat i přepsat
    public event Action? Udalost;    // zvenčí jen +=, -=
}

public static class Priklad
{
    public const string Popis = "Vztah mezi delegátem a událostí (README.md)";

    public static async Task Spustit()
    {
        var v = new Vydavatel();
        v.Delegat = () => { };               // přepíše všechny odběratele
        v.Delegat?.Invoke();                 // zvenčí možné
        v.Udalost += () => { };              // povoleno
        // v.Udalost = () => { };            // chyba kompilace
        // v.Udalost?.Invoke();              // chyba kompilace
    }
}
