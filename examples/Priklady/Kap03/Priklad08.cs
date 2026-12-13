// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Podmíněné příkazy“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad08;

public static class Priklad
{
    public const string Popis = "Podmíněné příkazy";

    public static async Task Spustit()
    {
        int body = 72;

        if (body >= 90)
        {
            Console.WriteLine("Výborně");
        }
        else if (body >= 50)
        {
            Console.WriteLine("Prospěl");
        }
        else
        {
            Console.WriteLine("Neprospěl");
        }
    }
}
