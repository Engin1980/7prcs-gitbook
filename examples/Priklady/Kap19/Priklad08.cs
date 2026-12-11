// Ukázka z kapitoly „Práce se soubory“, oddíl „Čtení a zápis textových souborů“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad08;

public static class Priklad
{
    public const string Popis = "Čtení a zápis textových souborů (README.md)";

    public static async Task Spustit()
    {
        string[] radky = { "Eva;30", "Jan;25", "Petr;41" };
        File.WriteAllLines("lide.csv", radky);

        foreach (string radek in File.ReadAllLines("lide.csv"))
        {
            string[] casti = radek.Split(';');
            Console.WriteLine($"{casti[0]} je starý {casti[1]} let.");
        }
    }
}
