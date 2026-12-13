// Ukázka z kapitoly „Delegáti a události“, oddíl „Vztah mezi delegátem a událostí“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap16.Priklad12;

class Publisher
{
    public Action? Callback;          // zvenčí lze zavolat i přepsat
    public event Action? Occurred;    // zvenčí jen +=, -=
}

public static class Priklad
{
    public const string Popis = "Vztah mezi delegátem a událostí (README.md)";

    public static async Task Spustit()
    {
        var v = new Publisher();
        v.Callback = () => { };               // přepíše všechny odběratele
        v.Callback?.Invoke();                 // zvenčí možné
        v.Occurred += () => { };              // povoleno
        // v.Occurred = () => { };            // chyba kompilace
        // v.Occurred?.Invoke();              // chyba kompilace
    }
}
