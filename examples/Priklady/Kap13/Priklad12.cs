// Ukázka z kapitoly „Výjimky“, oddíl „Výjimky v asynchronních metodách“
// Zdroj: techniky/vyjimky/vyjimky-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad12;

public static class Priklad
{
    public const string Popis = "Výjimky v asynchronních metodách (vyjimky-rozsireni.md)";

    public static async Task Spustit()
    {
        static Task NactiAsync() => Task.FromException(new IOException("Soubor nelze načíst."));

        try
        {
            await NactiAsync();
        }
        catch (IOException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
