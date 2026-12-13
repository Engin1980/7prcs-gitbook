// Ukázka z kapitoly „Datové typy v C#“, oddíl „Metody“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad13;

class Calculator
{
    // klasický zápis
    public int Sum(int a, int b)
    {
        return a + b;
    }

    // stejná metoda zapsaná pomocí =>
    public int SumShort(int a, int b) => a + b;
}

public static class Priklad
{
    public const string Popis = "Metody";

    public static async Task Spustit()
    {

    }
}
