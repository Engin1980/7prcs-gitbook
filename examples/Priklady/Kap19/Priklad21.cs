// Ukázka z kapitoly „Práce se soubory“, oddíl „System.Text.Json“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad21;

record Person(string Name, int Age);

public static class Priklad
{
    public const string Popis = "System.Text.Json (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        var person = new Person("Eva", 30);
        var options = new JsonSerializerOptions { WriteIndented = true };

        string json = JsonSerializer.Serialize(person, options);
        File.WriteAllText("osoba.json", json);

        string loaded = File.ReadAllText("osoba.json");
        Person? back = JsonSerializer.Deserialize<Person>(loaded);
        Console.WriteLine(back?.Name);   // Eva
    }
}
