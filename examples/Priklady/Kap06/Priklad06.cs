// Ukázka z kapitoly „Referenční datové typy“, oddíl „Nullable Reference Types“
// Zdroj: datove-typy/referencni-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap06.Priklad06;

public static class Priklad
{
    public const string Popis = "Nullable Reference Types (README.md)";

    public static async Task Spustit()
    {
        string jmeno = "Eva";
        // jmeno = null;          // varování: null do typu, který null nepřipouští

        string? prezdivka = null; // povoleno, otazník značí možný null
        // int delka = prezdivka.Length;   // varování: možný null

        if (prezdivka != null)
        {
            Console.WriteLine(prezdivka.Length);   // kompilátor ví, že tady null není
        }
    }
}
