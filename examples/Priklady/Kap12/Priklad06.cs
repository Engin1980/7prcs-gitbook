// Ukázka z kapitoly „Polymorfismus“, oddíl „Přetypování pomocí as a explicitní konverze“
// Zdroj: polymorfismus.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap12.Priklad04;   // Pes z dřívější ukázky

namespace Kap12.Priklad06;

class Kocka : Zvire
{
    public override string Zvuk() => "Mňau";
}

public static class Priklad
{
    public const string Popis = "Přetypování pomocí as a explicitní konverze (polymorfismus.md)";

    public static async Task Spustit()
    {
        Zvire z = new Kocka();

        Pes? a = z as Pes;          // null, objekt není pes
        Console.WriteLine(a == null);   // True

        // Pes b = (Pes)z;          // InvalidCastException za běhu

        Zvire jine = new Pes();
        Pes c = (Pes)jine;          // v pořádku, objekt skutečně je pes
    }
}
