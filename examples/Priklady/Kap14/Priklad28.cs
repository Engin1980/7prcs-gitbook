// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Required a init-only členy“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad28;

class Uzivatel
{
    public required string Login { get; init; }
    public string? Email { get; init; }
}

public static class Priklad
{
    public const string Popis = "Required a init-only členy (specificke-konstrukce-c-rozsireni.md)";

    public static async Task Spustit()
    {
        var u = new Uzivatel { Login = "eva" };
        // var chyba = new Uzivatel();   // chyba kompilace, chybí Login
    }
}
