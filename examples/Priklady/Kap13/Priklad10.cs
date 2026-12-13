// Ukázka z kapitoly „Výjimky“, oddíl „Zachování zásobníku volání při opětovném vyhození výjimky“
// Zdroj: techniky/vyjimky/vyjimky-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad10;

public static class Priklad
{
    public const string Popis = "Zachování zásobníku volání při opětovném vyhození výjimky (vyjimky-rozsireni.md)";

    public static async Task Spustit()
    {
        static void Process() => Console.WriteLine("Zpracování proběhlo.");

        try
        {
            Process();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Logování: {ex.Message}");
            throw;          // správně, zásobník zůstane zachován
            // throw ex;    // špatně, zásobník začíná až zde
        }
    }
}
