// Ukázka z kapitoly „Delegáti a události“, oddíl „Bezpečné vyvolávání událostí“
// Zdroj: techniky/delegati-a-udalosti/delegati-a-udalosti-rozsireni.md
//
// V kapitole je vidět jen cyklus uvnitř vyvolávací metody. Zde je zasazen do třídy,
// aby se dal přeložit a vyzkoušet.
using Kap16.Priklad15;   // ObjednavkaEventArgs z dřívější ukázky

namespace Kap16.Priklad16;

class Eshop
{
    public event EventHandler<OrderEventArgs>? OrderReceived;

    public void Accept(int number, decimal amount)
    {
        var e = new OrderEventArgs(number, amount);

        foreach (EventHandler<OrderEventArgs> subscriber
            in OrderReceived?.GetInvocationList() ?? Array.Empty<Delegate>())
        {
            try { subscriber(this, e); }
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
        eshop.OrderReceived += (s, e) => throw new InvalidOperationException("První odběratel selhal.");
        eshop.OrderReceived += (s, e) => Console.WriteLine($"Objednávka {e.Number}: {e.Amount} Kč");

        eshop.Accept(1, 250m);   // druhý odběratel se zavolá i přes chybu prvního
    }
}
