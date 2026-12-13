// Ukázka z kapitoly „Výjimky“, oddíl „Vyvolání výjimky pomocí throw“
// Zdroj: techniky/vyjimky/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad04;

public static class Priklad
{
    public const string Popis = "Vyvolání výjimky pomocí throw (README.md)";

    public static async Task Spustit()
    {
        static double SquareRoot(double x)
        {
            if (x < 0)
                throw new ArgumentOutOfRangeException(nameof(x), "Hodnota nesmí být záporná.");

            return Math.Sqrt(x);
        }

        try
        {
            SquareRoot(-4);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
