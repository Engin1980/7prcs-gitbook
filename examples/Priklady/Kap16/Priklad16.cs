// Ukázka z kapitoly „Delegáti a události“, oddíl „Bezpečné vyvolávání událostí“
// Zdroj: techniky/delegati-a-udalosti/delegati-a-udalosti-rozsireni.md
//
// V kapitole je vidět jen cyklus uvnitř vyvolávací metody. Zde je zasazen do třídy,
// aby se dal přeložit a vyzkoušet.
using Kap16.Priklad15;   // ObjednavkaEventArgs z dřívější ukázky

namespace Kap16.Priklad16;

class Eshop
{
    public event EventHandler<ObjednavkaEventArgs>? ObjednavkaPrijata;

    public void Prijmi(int cislo, decimal castka)
    {
        var e = new ObjednavkaEventArgs(cislo, castka);

        foreach (EventHandler<ObjednavkaEventArgs> odberatel
            in ObjednavkaPrijata?.GetInvocationList() ?? Array.Empty<Delegate>())
        {
            try { odberatel(this, e); }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }
    }
}

public static class Priklad
{
    public const string Popis = "Bezpečné vyvolávání událostí (delegati-a-udalosti-rozsireni.md)";

    public static async Task Spustit()
    {
        var eshop = new Eshop();
        eshop.ObjednavkaPrijata += (s, e) => throw new InvalidOperationException("První odběratel selhal.");
        eshop.ObjednavkaPrijata += (s, e) => Console.WriteLine($"Objednávka {e.Cislo}: {e.Castka} Kč");

        eshop.Prijmi(1, 250m);   // druhý odběratel se zavolá i přes chybu prvního
    }
}
