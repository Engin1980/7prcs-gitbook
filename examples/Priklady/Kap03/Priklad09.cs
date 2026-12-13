// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Podmíněné příkazy“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad09;

public static class Priklad
{
    public const string Popis = "Podmíněné příkazy";

    public static async Task Spustit()
    {
        int day = 3;

        switch (day)
        {
            case 1:
                Console.WriteLine("Pondělí");
                break;
            case 2:
                Console.WriteLine("Úterý");
                break;
            default:
                Console.WriteLine("Jiný den");
                break;
        }
    }
}
