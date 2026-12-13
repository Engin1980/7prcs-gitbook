// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Operátor null-coalescing (??)“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad05;

public static class Priklad
{
    public const string Popis = "Operátor null-coalescing (??)";

    public static async Task Spustit()
    {
        string? nickname = null;
        string? name = null;
        string? email = "eva@example.com";

        string salutation = nickname ?? name ?? email ?? "neznámý";
        Console.WriteLine(salutation);   // eva@example.com
    }
}
