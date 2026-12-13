// Ukázka z kapitoly „Výjimky“, oddíl „Bloky try, catch a finally“
// Zdroj: techniky/vyjimky/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad01;

public static class Priklad
{
    public const string Popis = "Bloky try, catch a finally (README.md)";

    public static async Task Spustit()
    {
        try
        {
            Console.Write("Zadejte číslo: ");
            int number = int.Parse(Console.ReadLine()!);
            Console.WriteLine(100 / number);
        }
        catch (FormatException)
        {
            Console.WriteLine("Nezadali jste číslo.");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Nulou nelze dělit.");
        }
        finally
        {
            Console.WriteLine("Konec zpracování.");
        }
    }
}
