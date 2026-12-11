// Ukázka z kapitoly „Dědičnost“, oddíl „Klíčové slovo protected“
// Zdroj: dedicnost-1.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap10.Priklad03;

class Zamestnanec
{
    protected decimal zaklad = 30000;
}

class Manazer : Zamestnanec
{
    public decimal Plat() => zaklad * 2;    // přístup z potomka je povolen
}

public static class Priklad
{
    public const string Popis = "Klíčové slovo protected (dedicnost-1.md)";

    public static async Task Spustit()
    {
        // new Zamestnanec().zaklad;                 // chyba kompilace, zvenčí není dostupné
    }
}
