// Ukázka z kapitoly „Polymorfismus“, oddíl „Virtuální volání metod a pozdní vazba“
// Zdroj: polymorfismus.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap12.Priklad04;

class Zvire
{
    public virtual string Zvuk() => "...";
    public string Typ() => "Zvíře";           // nevirtuální
}

class Pes : Zvire
{
    public override string Zvuk() => "Haf";
    public new string Typ() => "Pes";         // skrývá, nepřepisuje
}

public static class Priklad
{
    public const string Popis = "Virtuální volání metod a pozdní vazba (polymorfismus.md)";

    public static async Task Spustit()
    {
        Zvire z = new Pes();
        Console.WriteLine(z.Zvuk());   // Haf, rozhoduje skutečný typ objektu
        Console.WriteLine(z.Typ());    // Zvíře, rozhoduje typ proměnné
    }
}
