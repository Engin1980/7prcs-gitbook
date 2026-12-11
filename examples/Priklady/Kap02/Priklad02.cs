// Ukázka z kapitoly „Microsoft Visual Studio/Code“, oddíl „Chyby při kompilaci a jejich řešení“
// Zdroj: basics/microsoft-visual-studio-code/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap02.Priklad02;

public static class Priklad
{
    public const string Popis = "Chyby při kompilaci a jejich řešení (README.md)";

    public static async Task Spustit()
    {
        // Console.WritLine("Ahoj");   // záměrná chyba kompilace, proto zakomentováno
    }
}
