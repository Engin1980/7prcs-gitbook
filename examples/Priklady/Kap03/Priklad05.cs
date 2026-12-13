// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Konstanty“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad05;

public static class Priklad
{
    public const string Popis = "Konstanty";

    public static async Task Spustit()
    {
        const double Pi = 3.14159;
        // Pi = 3;   // chyba kompilace, konstantu nelze změnit
    }
}
