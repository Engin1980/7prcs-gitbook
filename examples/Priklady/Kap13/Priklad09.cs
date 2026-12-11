// Ukázka z kapitoly „Výjimky“, oddíl „Vnitřní výjimka (InnerException)“
// Zdroj: techniky/vyjimky/vyjimky-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad09;

public static class Priklad
{
    public const string Popis = "Vnitřní výjimka (InnerException) (vyjimky-rozsireni.md)";

    public static async Task Spustit()
    {
        static string NactiNastaveni(string cesta)
        {
            try
            {
                return File.ReadAllText(cesta);
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException("Nastavení se nepodařilo načíst.", ex);
            }
        }
    }
}
