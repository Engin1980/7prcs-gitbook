// Ukázka z kapitoly „Výjimky“, oddíl „Rozdíl mezi chybou kompilace a výjimkou za běhu“
// Zdroj: techniky/vyjimky/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad06;

public static class Priklad
{
    public const string Popis = "Rozdíl mezi chybou kompilace a výjimkou za běhu (README.md)";

    public static async Task Spustit()
    {
        // int a = "text";        // chyba kompilace, nelze přeložit   // záměrná chyba kompilace, proto zakomentováno

        int b = 0;
        int c = 10 / b;        // přeloží se, ale za běhu vyvolá DivideByZeroException
    }
}
