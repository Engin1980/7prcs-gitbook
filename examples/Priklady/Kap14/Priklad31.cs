// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „File-scoped namespaces“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md

// Zápis `namespace MyApp;` bez složených závorek platí pro celý file.
// Tento soubor jej používá hned v následující řádce.
namespace Kap14.Priklad31;

class Program { }

public static class Priklad
{
    public const string Popis = "File-scoped namespaces (specificke-konstrukce-c-rozsireni.md)";

    public static Task Spustit()
    {
        Console.WriteLine("Tento soubor sám používá file-scoped namespace: " + typeof(Program).Namespace);
        return Task.CompletedTask;
    }
}
