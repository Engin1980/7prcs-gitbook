// Ukázka z kapitoly „Polymorfismus“, oddíl „Typová kontrola pomocí is“
// Zdroj: polymorfismus.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap12.Priklad04;   // Pes z dřívější ukázky

namespace Kap12.Priklad05;

public static class Priklad
{
    public const string Popis = "Typová kontrola pomocí is (polymorfismus.md)";

    public static async Task Spustit()
    {
        Zvire z = new Pes();

        if (z is Pes pes)
        {
            Console.WriteLine("Je to pes: " + pes.Zvuk());   // proměnná pes je typu Pes
        }

        Console.WriteLine(z is Zvire);   // True, pes je také zvíře
        Console.WriteLine(z is not null); // True
    }
}
