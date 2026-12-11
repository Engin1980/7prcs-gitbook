// Společné typy ukázek kapitoly „Specifické konstrukce C#“.
// Několik ukázek v kapitole navazuje na jednoduchou třídu Osoba a dvojici Zvire/Pes.
namespace Kap14;

class Osoba
{
    public string Jmeno { get; set; } = "";
    public int Vek { get; set; }
}

class Zvire { }

class Pes : Zvire { }
