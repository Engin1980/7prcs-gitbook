// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Proměnné“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad04;

public static class Priklad
{
    public const string Popis = "Proměnné";

    public static async Task Spustit()
    {
        int age = 20;
        string name = "Tomáš";
        double height;
        height = 1.82;
        Console.WriteLine($"{name} je starý {age} let.");   // Tomáš je starý 20 let.
    }
}
