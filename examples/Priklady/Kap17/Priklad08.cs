// Ukázka z kapitoly „Asynchronní programování“, oddíl „Zpracování výjimek v asynchronních metodách“
// Zdroj: techniky/asynchronni-programovani/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad08;

public static class Priklad
{
    public const string Popis = "Zpracování výjimek v asynchronních metodách (README.md)";

    public static async Task Spustit()
    {
        static async Task SelhAsync()
        {
            await Task.Delay(100);
            throw new InvalidOperationException("Něco se pokazilo.");
        }

        try
        {
            await SelhAsync();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);   // Něco se pokazilo.
        }
    }
}
