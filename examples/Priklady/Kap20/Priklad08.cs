// Ukázka z kapitoly „Lambda výrazy“, oddíl „Základní typy lambda výrazů“
// Zdroj: techniky/lambda-vyrazy/README.md

namespace Kap20.Priklad08;

public static class Priklad
{
    public const string Popis = "Základní typy lambda výrazů (README.md)";

    public static async Task Spustit()
    {
        var ceny = new List<decimal> { 120m, 45m, 300m, 80m, 15m };

        // predikát: které ceny jsou vyšší než 50?
        var drahe = ceny.Where(c => c > 50);

        // selector: přepočet na ceny s DPH
        var sDph = ceny.Select(c => c * 1.21m);

        // Func: vlastní výpočet slevy
        Func<decimal, decimal, decimal> sleva = (cena, procenta) => cena * (100 - procenta) / 100;

        // Action: výpis každé ceny
        ceny.ForEach(c => Console.WriteLine($"Cena: {c} Kč"));

        Console.WriteLine(string.Join(", ", drahe));                        // 120, 300, 80
        Console.WriteLine(string.Join(", ", sDph.Select(c => c.ToString("0.00"))));   // 145,20, 54,45, 363,00, 96,80, 18,15
        Console.WriteLine(sleva(200m, 15m));                                // 170
    }
}
