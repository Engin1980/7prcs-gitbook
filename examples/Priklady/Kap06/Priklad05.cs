// Ukázka z kapitoly „Referenční datové typy“, oddíl „Null reference“
// Zdroj: datove-typy/referencni-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap06.Priklad01;   // Person z dřívější ukázky

namespace Kap06.Priklad05;

public static class Priklad
{
    public const string Popis = "Null reference (README.md)";

    public static async Task Spustit()
    {
        Person? nobody = null;
        Console.WriteLine(nobody == null);        // True

        if (nobody != null)
        {
            nobody.Introduce();                    // bezpečné, volá se jen při existenci objektu
        }
    }
}
