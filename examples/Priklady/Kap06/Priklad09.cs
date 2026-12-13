// Ukázka z kapitoly „Referenční datové typy“, oddíl „Init-only vlastnosti“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap06.Priklad09;

class Customer
{
    public required string Name { get; init; }     // povinné při vytváření
    public required string Email { get; init; }
    public string? Phone { get; init; }           // nepovinné
}

public static class Priklad
{
    public const string Popis = "Init-only vlastnosti";

    public static async Task Spustit()
    {
        var ok = new Customer { Name = "Eva", Email = "eva@example.com" };
        // var chyba = new Customer { Name = "Petr" };   // chyba kompilace, chybí Email
    }
}
