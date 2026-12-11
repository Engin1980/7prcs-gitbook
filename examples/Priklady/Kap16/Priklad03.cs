// Ukázka z kapitoly „Delegáti a události“, oddíl „Volání delegáta“
// Zdroj: techniky/delegati-a-udalosti/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap16.Priklad01;   // Operace z dřívější ukázky

namespace Kap16.Priklad03;

public static class Priklad
{
    public const string Popis = "Volání delegáta (README.md)";

    public static async Task Spustit()
    {
        static int Secti(int a, int b) => a + b;
        static int Vynasob(int a, int b) => a * b;

        Operace op = Secti;
        Console.WriteLine(op(3, 4));     // 7

        op = Vynasob;
        Console.WriteLine(op(3, 4));     // 12
    }
}
