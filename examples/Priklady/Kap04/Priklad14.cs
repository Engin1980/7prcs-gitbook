// Ukázka z kapitoly „Datové typy v C#“, oddíl „Konstruktor“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap04.Priklad08;   // Ucet z dřívější ukázky

namespace Kap04.Priklad14;

public static class Priklad
{
    public const string Popis = "Konstruktor (README.md)";

    public static async Task Spustit()
    {
        var account = new Account("Eva", 1000m);
        account.Deposit(250m);
        Console.WriteLine(account.Balance);   // 1250
    }
}
