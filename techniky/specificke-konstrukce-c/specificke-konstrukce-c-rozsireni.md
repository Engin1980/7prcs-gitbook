# Specifické konstrukce C# - rozšíření

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](./) a není nezbytným minimem. Jde o přehled dalších jazykových prvků, se kterými se v praxi často setkáte při čtení cizího kódu. Každý je představen stručně, aby bylo jasné, co dělá a kdy se hodí.

## Lokální funkce (Local Functions)

**Lokální funkce** je funkce deklarovaná uvnitř jiné metody. Je viditelná pouze v ní a má přístup k jejím proměnným. Hodí se pro pomocnou logiku, kterou nechceme zveřejňovat.

```csharp
static int SoucetCtvercu(int[] cisla)
{
    int soucet = 0;
    foreach (int c in cisla) soucet += Ctverec(c);
    return soucet;

    static int Ctverec(int x) => x * x;
}
```

## Lambda výrazy a anonymní funkce

**Lambda výraz** je stručný zápis funkce bez názvu pomocí operátoru `=>`. Předává se jako argument nebo se ukládá do proměnné typu delegáta. Lambdy jsou základem LINQ a podrobněji se jim věnujeme v kapitole o delegátech.

```csharp
Func<int, int> dvojnasobek = x => x * 2;
Console.WriteLine(dvojnasobek(5));   // 10
```

## Expression-bodied members

Členy, jejichž tělo je jediný výraz, lze zapsat pomocí `=>` místo složených závorek. Platí pro metody, vlastnosti, konstruktory i indexery.

```csharp
class Kruh
{
    public double R { get; init; }
    public double Obsah => Math.PI * R * R;           // vlastnost
    public string Popis() => $"Kruh o poloměru {R}";  // metoda
}
```

## Auto-implemented properties

Automatické vlastnosti `{ get; set; }` jsme již poznali v kapitole o referenčních typech. Kompilátor za ně vytvoří skryté pole, a nemusíme tedy psát vlastní.

## Required a init-only členy

Modifikátor **`required`** vynutí, aby byl člen nastaven při vytváření objektu. V kombinaci s `init` tak zajistí povinné a po vytvoření neměnné vlastnosti.

```csharp
class Uzivatel
{
    public required string Login { get; init; }
    public string? Email { get; init; }
}

var u = new Uzivatel { Login = "eva" };
// var chyba = new Uzivatel();   // chyba kompilace, chybí Login
```

## Property patterns

**Vzor vlastností** porovnává hodnoty vlastností objektu přímo ve vzoru.

```csharp
static string Typ(Uzivatel u) => u switch
{
    { Email: null } => "bez e-mailu",
    { Email: var e } when e.EndsWith("@firma.cz") => "interní",
    _ => "externí"
};
```

## Primary constructors

**Primární konstruktor** uvede parametry konstruktoru přímo za názvem třídy a ty jsou pak dostupné v celém těle. Zkracuje zápis tříd, které jen ukládají předané hodnoty.

```csharp
class Osoba(string jmeno, int vek)
{
    public string Jmeno { get; } = jmeno;
    public int Vek => vek;
}
```

## File-scoped namespaces

Zápis `namespace Projekt;` bez složených závorek platí pro celý soubor a ušetří jednu úroveň odsazení.

```csharp
namespace MojeAplikace;

class Program { }
```

## Global using directives

Příkaz `global using System.Text;` v libovolném souboru zpřístupní jmenný prostor v celém projektu. Šablony projektů používají _implicit usings_, které jsou jejich automatickou verzí.

## Using declarations

**Deklarace using** bez bloku uvolní prostředek na konci aktuálního bloku, takže ušetří odsazení.

```csharp
{
  using var soubor = new StreamReader("data.txt");
  Console.WriteLine(soubor.ReadLine());
  // soubor se uvolní na konci bloku
}
// zde již proměnná "soubor" neexistuje a připojený soubor je korektně uzavřen
```

## Alias directives

Klíčové slovo `using` lze použít i k vytvoření **aliasu** pro dlouhý název typu nebo jmenný prostor.

```csharp
using Seznam = System.Collections.Generic.List<string>;
using Bod = (int X, int Y);

Seznam s = new();
Bod b = (1, 2);
```

## Partial classes, partial methods a partial properties

Klíčové slovo **`partial`** dovoluje rozdělit definici třídy mezi více souborů. Využívá se zejména u automaticky generovaného kódu, například u formulářů ve WinForms, kdy jeden soubor generuje návrhář a druhý píše programátor. Metody a vlastnosti lze deklarovat v jednom souboru a implementovat v druhém.

```csharp
// soubor Osoba.Data.cs
partial class Osoba { public string Jmeno { get; set; } = ""; }

// soubor Osoba.Chovani.cs
partial class Osoba { public void Pozdrav() => Console.WriteLine(Jmeno); }
```

## Ref returns a ref locals

Metoda může vrátit **odkaz** na proměnnou místo kopie hodnoty (`ref return`) a volající jej uloží do lokální referenční proměnné (`ref local`). Změna provedená přes tento odkaz se projeví v původním úložišti. Používá se při optimalizaci výkonu, běžně ho nepotřebujeme.

```csharp
static ref int Najdi(int[] pole, int index) => ref pole[index];

int[] data = { 1, 2, 3 };
ref int prvek = ref Najdi(data, 1);
prvek = 99;
Console.WriteLine(data[1]);   // 99
```

## Klíčové slovo dynamic

Proměnná typu **`dynamic`** obchází kontrolu typů při překladu a všechny členy se vyhodnocují až za běhu. Pokud člen neexistuje, nastane výjimka za běhu. Používá se při spolupráci s dynamickými jazyky nebo COM, jinak se mu vyhýbáme, protože přicházíme o výhody statického typování.

```csharp
dynamic x = "text";
Console.WriteLine(x.Length);   // 4, ověří se za běhu
x = 42;
Console.WriteLine(x + 1);      // 43
```

## Discard operator (\_)

**Zahazovací proměnná** `_` slouží k ignorování hodnoty, kterou nepotřebujeme, například výstupního parametru nebo části rozkladu.

```csharp
if (int.TryParse("123", out _))
{
    Console.WriteLine("Je to číslo.");
}
var (nazev, _) = ("Eva", 30);
```

## Target-typed new expressions

Pokud je typ znám z kontextu, lze jej za `new` vynechat.

```csharp
List<string> seznam = new();
Osoba o = new() { Jmeno = "Eva" };
```

## Default literals a default expressions

Výraz **`default`** vrací výchozí hodnotu typu: 0 pro čísla, `false` pro `bool` a `null` pro referenční typy.

```csharp
int a = default;              // 0
string? s = default;          // null
var b = default(DateTime);    // 1. 1. 0001
```

## Record types a with expressions

Záznamy a výraz `with` pro vytváření upravených kopií jsme podrobně probrali v samostatné kapitole [Record](../../datove-typy/record.md).

## Checked a unchecked výrazy

Výraz `checked(a + b)` vyvolá při přetečení výjimku, `unchecked(a + b)` ji potlačí. Podrobněji viz rozšiřující část kapitoly [Datové typy v C#](../../datove-typy/datove-typy-v-c/datove-typy-v-c-rozsireni.md).

## Caller Information Attributes

**Atributy informací o volajícím** doplní do volitelných parametrů název metody, soubor a řádek, odkud byla metoda zavolána. Hodí se pro logování a ladění.

```csharp
static void Loguj(string zprava,
    [CallerMemberName] string metoda = "",
    [CallerLineNumber] int radek = 0)
{
    Console.WriteLine($"{metoda}:{radek} {zprava}");
}
```

Atributy jsou ve jmenném prostoru `System.Runtime.CompilerServices`. Při volání `Loguj("Start")` z metody `Main` se vypíše například `Main:12 Start`.

## Shrnutí

**Lokální funkce** a **lambda výrazy** zapisují menší funkce přímo do kódu, **členy s výrazovým tělem** zkracují jednoduché metody a vlastnosti. Modifikátor `required` a vlastnosti `init` pomáhají vytvářet povinná a neměnná data. **Property patterns** porovnávají vlastnosti objektu, **primární konstruktory** zkracují zápis tříd. **File-scoped namespaces**, **global using**, **using declarations** a **aliasy** zjednodušují strukturu souborů. **Partial** rozděluje typ do více souborů, **ref return** vrací odkazy na úložiště a **dynamic** odkládá kontrolu typů na běh. **Discard** `_`, **target-typed new** a výraz `default` zkracují zápis. Záznamy a `with`, `checked` a `unchecked` jsme již poznali v dřívějších kapitolách a atributy **Caller Information** doplňují informace o volajícím.
