// Ukázka z kapitoly „Výjimky“, oddíl „Bloky try, catch a finally“
// Zdroj: techniky/vyjimky/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad02;

public static class Priklad
{
    public const string Popis = "Bloky try, catch a finally (README.md)";

    public static async Task Spustit()
    {
        try
        {
            File.ReadAllText("neexistuje.txt");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine(ex.Message);      // popis chyby
            Console.WriteLine(ex.FileName);     // název hledaného souboru
        }
    }
}
