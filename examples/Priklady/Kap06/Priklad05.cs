// Ukázka z kapitoly „Referenční datové typy“, oddíl „Null reference“
// Zdroj: datove-typy/referencni-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap06.Priklad01;   // Osoba z dřívější ukázky

namespace Kap06.Priklad05;

public static class Priklad
{
    public const string Popis = "Null reference (README.md)";

    public static async Task Spustit()
    {
        Osoba? nikdo = null;
        Console.WriteLine(nikdo == null);        // True

        if (nikdo != null)
        {
            nikdo.Predstav();                    // bezpečné, volá se jen při existenci objektu
        }
    }
}
