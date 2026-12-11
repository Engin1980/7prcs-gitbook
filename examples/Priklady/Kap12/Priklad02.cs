// Ukázka z kapitoly „Polymorfismus“, oddíl „Polymorfismus prostřednictvím rozhraní“
// Zdroj: polymorfismus.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap12.Priklad02;

interface IPlatebniMetoda
{
    string Zaplat(decimal castka);
}

class Karta : IPlatebniMetoda
{
    public string Zaplat(decimal castka) => $"Zaplaceno kartou: {castka} Kč";
}

class Hotovost : IPlatebniMetoda
{
    public string Zaplat(decimal castka) => $"Zaplaceno v hotovosti: {castka} Kč";
}

public static class Priklad
{
    public const string Popis = "Polymorfismus prostřednictvím rozhraní (polymorfismus.md)";

    public static async Task Spustit()
    {
        static void Pokladna(IPlatebniMetoda metoda) =>
            Console.WriteLine(metoda.Zaplat(250m));

        Pokladna(new Karta());      // Zaplaceno kartou: 250 Kč
        Pokladna(new Hotovost());   // Zaplaceno v hotovosti: 250 Kč
    }
}
