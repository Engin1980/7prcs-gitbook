// Ukázka z kapitoly „Datové typy v C#“, oddíl „Funkce ToString()“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap04.Priklad07;   // třída Ucet z dřívější ukázky

namespace Kap04.Priklad10;

public static class Priklad
{
    public const string Popis = "Funkce ToString() (README.md)";

    public static async Task Spustit()
    {
        var account = new Account("Eva", 1000m);
        account.Deposit(250m);   // z předchozí ukázky

        Console.WriteLine(account);   // Eva: 1250 Kč
    }
}
