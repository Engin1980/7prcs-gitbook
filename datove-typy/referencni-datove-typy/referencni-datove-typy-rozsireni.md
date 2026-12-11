# Referenční datové typy - rozšíření

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](./) a není nezbytným minimem. Podíváme se na automatické a init-only vlastnosti, vnořené třídy, chybu `NullReferenceException` a kompozici objektů.

## Automatické vlastnosti

**Automatická vlastnost** (_auto-implemented property_) je vlastnost, u které kompilátor sám vytvoří skryté pole, a proto nemusíme psát těla `get` a `set`. Hodí se všude tam, kde vlastnost pouze ukládá hodnotu. Můžeme jí určit výchozí hodnotu a omezit přístup k jednotlivým částem.

```csharp
class Produkt
{
    public string Nazev { get; set; } = "";          // výchozí hodnota
    public decimal Cena { get; private set; }        // zapisovat lze jen uvnitř třídy
    public int Id { get; }                           // jen pro čtení, nastaví se v konstruktoru

    public Produkt(int id, decimal cena)
    {
        Id = id;
        Cena = cena;
    }
}
```

Vlastnost `Cena` lze zvenčí číst, ale měnit ji může jen třída sama. Vlastnost `Id` lze nastavit pouze v konstruktoru nebo při deklaraci. Pokud později potřebujeme přidat kontrolu hodnoty, změníme vlastnost na plnou beze změny kódu, který ji používá.

## Init-only vlastnosti

Vlastnost s přístupovou metodou **`init`** místo `set` lze nastavit pouze při vytváření objektu, ať už v konstruktoru, nebo v inicializátoru objektu. Poté se stává neměnnou. Je to praktický způsob, jak vytvořit neměnný objekt bez psaní konstruktoru s mnoha parametry.

```csharp
class Adresa
{
    public string Ulice { get; init; } = "";
    public string Mesto { get; init; } = "";
}

var a = new Adresa { Ulice = "Hlavní 1", Mesto = "Ostrava" };
// a.Mesto = "Praha";   // chyba kompilace, hodnotu nelze po vytvoření změnit
```

Chyba kompilace u druhého zápisu nás ochrání před nechtěnou změnou. K nastavení povinných hodnot lze navíc použít klíčové slovo `required`, které vynutí jejich zadání při vytváření objektu.

```csharp
class Zakaznik
{
    public required string Jmeno { get; init; }     // povinné při vytváření
    public required string Email { get; init; }
    public string? Telefon { get; init; }           // nepovinné
}

var ok = new Zakaznik { Jmeno = "Eva", Email = "eva@example.com" };
// var chyba = new Zakaznik { Jmeno = "Petr" };   // chyba kompilace, chybí Email
```

Vlastnosti označené `required` musíme při vytvoření objektu nastavit, jinak kompilátor nahlásí chybu. Nepovinná vlastnost `Telefon` zůstane prázdná. Společně s `init` tak získáme objekt, který je po vytvoření úplný a dále se nemění.

## Vnořené třídy

**Vnořená třída** je třída deklarovaná uvnitř jiné třídy. Používáme ji tehdy, když pomocný typ dává smysl jen v souvislosti s vnější třídou a nemá být dostupný ostatnímu kódu. Přístup k ní lze omezit modifikátorem, například `private`.

```csharp
class Objednavka
{
    private class Polozka
    {
        public string Nazev { get; set; } = "";
        public int Pocet { get; set; }
    }

    private readonly List<Polozka> polozky = new();

    public void Pridej(string nazev, int pocet) =>
        polozky.Add(new Polozka { Nazev = nazev, Pocet = pocet });

    public int CelkemKusu() => polozky.Sum(p => p.Pocet);
}
```

Třída `Polozka` je viditelná jen uvnitř `Objednavka`, takže vnější kód o ní neví. Vnořenou třídu lze zvenčí použít pouze tehdy, je-li veřejná, a to zápisem `Objednavka.Polozka`.

## NullReferenceException

Pokud se pokusíme zavolat metodu nebo přečíst vlastnost přes odkaz, který je `null`, vyvolá se za běhu výjimka **`NullReferenceException`**. Je to jedna z nejčastějších chyb začátečníků a její zpráva neříká, který odkaz byl `null`, proto je důležité hledat příčinu systematicky: kdy a kde měla proměnná dostat hodnotu.

```csharp
Osoba? osoba = null;
// Console.WriteLine(osoba.Jmeno);   // NullReferenceException za běhu

if (osoba is not null)
{
    Console.WriteLine(osoba.Jmeno);
}
Console.WriteLine(osoba?.Jmeno ?? "neznámé");   // bezpečný přístup s výchozí hodnotou
```

Chyba se předchází především důsledným používáním nullable reference types, kontrolou hodnoty před použitím a operátory `?.` a `??`. Vyhnout se jí pomáhá také inicializace vlastností výchozí hodnotou (například prázdný řetězec). Mechanismům zpracování výjimek se věnuje samostatná kapitola.

## Kompozice objektů

**Kompozice** je situace, kdy objekt obsahuje jiné objekty jako své části. Vztah vyjadřujeme slovy „má“: auto **má** motor, objednávka **má** položky. Je to jeden ze základních způsobů, jak z jednoduchých objektů skládat složitější. Je užitečná i jako alternativa k dědičnosti, které se věnujeme později.

```csharp
class Motor
{
    public int Vykon { get; init; }
}

class Auto
{
    public string Znacka { get; init; } = "";
    public Motor Motor { get; init; } = new Motor();

    public void Popis() => Console.WriteLine($"{Znacka}, výkon {Motor.Vykon} kW");
}

var auto = new Auto { Znacka = "Škoda", Motor = new Motor { Vykon = 85 } };
auto.Popis();   // Škoda, výkon 85 kW
```

Třída `Auto` obsahuje objekt typu `Motor`. Dobrým zvykem je, aby vnitřní objekt nebyl `null`, a proto jej inicializujeme výchozí hodnotou. Pokud vnější objekt zaniká společně s vnitřním, mluvíme o kompozici v užším smyslu, pokud vnitřní objekt může existovat samostatně, o agregaci.

## Shrnutí

**Automatické vlastnosti** zkracují zápis, protože kompilátor vytvoří pole sám a lze jim přidělit výchozí hodnotu i omezený přístup. **Init-only vlastnosti** (`init`) lze nastavit pouze při vytváření objektu, a pomáhají tak vytvářet neměnné objekty. **Vnořené třídy** ukrývají pomocné typy uvnitř vnější třídy. **`NullReferenceException`** vzniká při použití odkazu s hodnotou `null` a předchází jí se kontrolami a operátory `?.` a `??`. **Kompozice** vyjadřuje vztah „má“, kdy objekt obsahuje jiné objekty jako své části.
