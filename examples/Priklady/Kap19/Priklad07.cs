// Ukázka z kapitoly „Práce se soubory“, oddíl „Čtení a zápis textových souborů“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad07;

public static class Priklad
{
    public const string Popis = "Čtení a zápis textových souborů (README.md)";

    public static async Task Spustit()
    {
        string[] lines = { "Eva;30", "Jan;25", "Petr;41" };
        File.WriteAllLines("lide.csv", lines);

        foreach (string line in File.ReadAllLines("lide.csv"))
        {
            string[] parts = line.Split(';');
            Console.WriteLine($"{parts[0]} je starý {parts[1]} let.");
        }
    }
}
