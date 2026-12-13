// Ukázka z kapitoly „Polymorfismus“, oddíl „Polymorfismus prostřednictvím rozhraní“
// Zdroj: polymorfismus.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap12.Priklad02;

interface IPaymentMethod
{
    string Pay(decimal amount);
}

class Card : IPaymentMethod
{
    public string Pay(decimal amount) => $"Zaplaceno kartou: {amount} Kč";
}

class Cash : IPaymentMethod
{
    public string Pay(decimal amount) => $"Zaplaceno v hotovosti: {amount} Kč";
}

public static class Priklad
{
    public const string Popis = "Polymorfismus prostřednictvím rozhraní (polymorfismus.md)";

    public static async Task Spustit()
    {
        static void Checkout(IPaymentMethod method) =>
            Console.WriteLine(method.Pay(250m));

        Checkout(new Card());      // Zaplaceno kartou: 250 Kč
        Checkout(new Cash());   // Zaplaceno v hotovosti: 250 Kč
    }
}
