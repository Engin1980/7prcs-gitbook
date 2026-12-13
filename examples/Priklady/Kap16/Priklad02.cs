// Ukázka z kapitoly „Delegáti a události“, oddíl „Vytvoření instance delegáta“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap16.Priklad01;   // Operace z dřívější ukázky

namespace Kap16.Priklad02;

public static class Priklad
{
    public const string Popis = "Vytvoření instance delegáta (README.md)";

    public static async Task Spustit()
    {
        static int AddUp(int a, int b) => a + b;
        static int Multiply(int a, int b) => a * b;

        Operation op = AddUp;          // delegát ukazuje na metodu AddUp
        op = Multiply;                // přesměrujeme na jinou metodu
    }
}
