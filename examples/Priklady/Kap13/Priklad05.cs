// Ukázka z kapitoly „Výjimky“, oddíl „Vytvoření vlastní výjimky“
// Zdroj: techniky/vyjimky/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad05;

class NedostatekProstredkuException : Exception
{
    public decimal Chybi { get; }

    public NedostatekProstredkuException(decimal chybi)
        : base($"Na účtu chybí {chybi} Kč.")
    {
        Chybi = chybi;
    }
}

class Ucet
{
    public decimal Zustatek { get; private set; } = 500;

    public void Vyber(decimal castka)
    {
        if (castka > Zustatek)
            throw new NedostatekProstredkuException(castka - Zustatek);
        Zustatek -= castka;
    }
}

public static class Priklad
{
    public const string Popis = "Vytvoření vlastní výjimky (README.md)";

    public static async Task Spustit()
    {
        try
        {
            new Ucet().Vyber(800);
        }
        catch (NedostatekProstredkuException ex)
        {
            Console.WriteLine(ex.Message);   // Na účtu chybí 300 Kč.
        }
    }
}
