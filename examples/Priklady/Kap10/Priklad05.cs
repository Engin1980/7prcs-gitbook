// Ukázka z kapitoly „Dědičnost“, oddíl „Virtuální metody a přepisování“
// Zdroj: dedicnost-1.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap10.Priklad05;

class Zvire
{
    public virtual string Zvuk() => "...";
}

class Pes : Zvire
{
    public override string Zvuk() => "Haf";
}

class Kocka : Zvire
{
    public override string Zvuk() => "Mňau";
}

public static class Priklad
{
    public const string Popis = "Virtuální metody a přepisování (dedicnost-1.md)";

    public static async Task Spustit()
    {
        Zvire[] zvirata = { new Pes(), new Kocka(), new Zvire() };
        foreach (Zvire z in zvirata)
        {
            Console.WriteLine(z.Zvuk());   // Haf, Mňau, ...
        }
    }
}
