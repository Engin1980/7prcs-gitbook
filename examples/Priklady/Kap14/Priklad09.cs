// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Null-conditional operátor (?. a ?[])“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad09;

public static class Priklad
{
    public const string Popis = "Null-conditional operátor (?. a ?[])";

    public static async Task Spustit()
    {
        var person = new { Address = new { City = "Brno" } };
        // bez operátoru ?.
        string city1;
        if (person != null && person.Address != null && person.Address.City != null)
        {
            city1 = person.Address.City.ToUpper();
        }
        else
        {
            city1 = "neuvedeno";
        }

        // s operátorem ?.
        string city2 = person?.Address?.City?.ToUpper() ?? "neuvedeno";
    }
}
