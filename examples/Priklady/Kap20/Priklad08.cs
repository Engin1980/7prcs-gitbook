// Ukázka z kapitoly „Lambda výrazy“, oddíl „Základní typy lambda výrazů“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad08;

public static class Priklad
{
    public const string Popis = "Základní typy lambda výrazů (README.md)";

    public static async Task Spustit()
    {
        var prices = new List<decimal> { 120m, 45m, 300m, 80m, 15m };

        // predikát: které ceny jsou vyšší než 50?
        var expensive = prices.Where(c => c > 50);

        // selector: přepočet na ceny s DPH
        var withVat = prices.Select(c => c * 1.21m);

        // Func: vlastní výpočet slevy
        Func<decimal, decimal, decimal> discount = (price, percent) => price * (100 - percent) / 100;

        // Action: výpis každé ceny
        prices.ForEach(c => Console.WriteLine($"Cena: {c} Kč"));

        Console.WriteLine(string.Join(", ", expensive));                        // 120, 300, 80
        Console.WriteLine(string.Join(", ", withVat.Select(c => c.ToString("0.00"))));   // 145,20, 54,45, 363,00, 96,80, 18,15
        Console.WriteLine(discount(200m, 15m));                                // 170
    }
}
