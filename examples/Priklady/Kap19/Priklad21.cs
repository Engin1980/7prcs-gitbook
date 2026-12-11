// Ukázka z kapitoly „Práce se soubory“, oddíl „System.Text.Json“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad21;

record Osoba(string Jmeno, int Vek);

public static class Priklad
{
    public const string Popis = "System.Text.Json (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        var osoba = new Osoba("Eva", 30);
        var moznosti = new JsonSerializerOptions { WriteIndented = true };

        string json = JsonSerializer.Serialize(osoba, moznosti);
        File.WriteAllText("osoba.json", json);

        string nacteny = File.ReadAllText("osoba.json");
        Osoba? zpet = JsonSerializer.Deserialize<Osoba>(nacteny);
        Console.WriteLine(zpet?.Jmeno);   // Eva
    }
}
