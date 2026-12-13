# Referenční datové typy - rozšíření

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](./) a není nezbytným minimem. Podíváme se na automatické a init-only vlastnosti, vnořené třídy, chybu `NullReferenceException` a kompozici objektů.

## Automatické vlastnosti

**Automatická vlastnost** (_auto-implemented property_) je vlastnost, u které kompilátor sám vytvoří skryté pole, a proto nemusíme psát těla `get` a `set`. Hodí se všude tam, kde vlastnost pouze ukládá hodnotu. Můžeme jí určit výchozí hodnotu a omezit přístup k jednotlivým částem.

```csharp
class Product
{
    public string Title { get; set; } = "";          // výchozí hodnota
    public decimal Price { get; private set; }        // zapisovat lze jen uvnitř třídy
    public int Id { get; }                           // jen pro čtení, nastaví se v konstruktoru

    public Product(int id, decimal price)
    {
        Id = id;
        Price = price;
    }
}
```

Vlastnost `Price` lze zvenčí číst, ale měnit ji může jen třída sama. Vlastnost `Id` lze nastavit pouze v konstruktoru nebo při deklaraci. Pokud později potřebujeme přidat kontrolu hodnoty, změníme vlastnost na plnou beze změny kódu, který ji používá.

## Init-only vlastnosti

Vlastnost s přístupovou metodou **`init`** místo `set` lze nastavit pouze při vytváření objektu, ať už v konstruktoru, nebo v inicializátoru objektu. Poté se stává neměnnou. Je to praktický způsob, jak vytvořit neměnný objekt bez psaní konstruktoru s mnoha parametry.

```csharp
class Address
{
    public string Street { get; init; } = "";
    public string City { get; init; } = "";
}

var a = new Address { Street = "Hlavní 1", City = "Ostrava" };
// a.City = "Praha";   // chyba kompilace, hodnotu nelze po vytvoření změnit
```

Chyba kompilace u druhého zápisu nás ochrání před nechtěnou změnou. K nastavení povinných hodnot lze navíc použít klíčové slovo `required`, které vynutí jejich zadání při vytváření objektu.

```csharp
class Customer
{
    public required string Name { get; init; }     // povinné při vytváření
    public required string Email { get; init; }
    public string? Phone { get; init; }           // nepovinné
}

var ok = new Customer { Name = "Eva", Email = "eva@example.com" };
// var chyba = new Customer { Name = "Petr" };   // chyba kompilace, chybí Email
```

Vlastnosti označené `required` musíme při vytvoření objektu nastavit, jinak kompilátor nahlásí chybu. Nepovinná vlastnost `Phone` zůstane prázdná. Společně s `init` tak získáme objekt, který je po vytvoření úplný a dále se nemění.

## Vnořené třídy

**Vnořená třída** je třída deklarovaná uvnitř jiné třídy. Používáme ji tehdy, když pomocný typ dává smysl jen v souvislosti s vnější třídou a nemá být dostupný ostatnímu kódu. Přístup k ní lze omezit modifikátorem, například `private`.

```csharp
class Order
{
    private class Item
    {
        public string Title { get; set; } = "";
        public int Count { get; set; }
    }

    private readonly List<Item> items = new();

    public void Add(string title, int count) =>
        items.Add(new Item { Title = title, Count = count });

    public int TotalCount() => items.Sum(p => p.Count);
}
```

Třída `Item` je viditelná jen uvnitř `Order`, takže vnější kód o ní neví. Vnořenou třídu lze zvenčí použít pouze tehdy, je-li veřejná, a to zápisem `Order.Item`.

## NullReferenceException

Pokud se pokusíme zavolat metodu nebo přečíst vlastnost přes odkaz, který je `null`, vyvolá se za běhu výjimka **`NullReferenceException`**. Je to jedna z nejčastějších chyb začátečníků a její zpráva neříká, který odkaz byl `null`, proto je důležité hledat příčinu systematicky: kdy a kde měla proměnná dostat hodnotu.

```csharp
Person? person = null;
// Console.WriteLine(person.Name);   // NullReferenceException za běhu

if (person is not null)
{
    Console.WriteLine(person.Name);
}
Console.WriteLine(person?.Name ?? "neznámé");   // bezpečný přístup s výchozí hodnotou
```

Chyba se předchází především důsledným používáním nullable reference types, kontrolou hodnoty před použitím a operátory `?.` a `??`. Vyhnout se jí pomáhá také inicializace vlastností výchozí hodnotou (například prázdný řetězec). Mechanismům zpracování výjimek se věnuje samostatná kapitola.

## Kompozice objektů

**Kompozice** je situace, kdy objekt obsahuje jiné objekty jako své části. Vztah vyjadřujeme slovy „má“: auto **má** motor, objednávka **má** položky. Je to jeden ze základních způsobů, jak z jednoduchých objektů skládat složitější. Je užitečná i jako alternativa k dědičnosti, které se věnujeme později.

```csharp
class Engine
{
    public int Power { get; init; }
}

class Car
{
    public string Brand { get; init; } = "";
    public Engine Engine { get; init; } = new Engine();

    public void Description() => Console.WriteLine($"{Brand}, výkon {Engine.Power} kW");
}

var car = new Car { Brand = "Škoda", Engine = new Engine { Power = 85 } };
car.Description();   // Škoda, výkon 85 kW
```

Třída `Car` obsahuje objekt typu `Engine`. Dobrým zvykem je, aby vnitřní objekt nebyl `null`, a proto jej inicializujeme výchozí hodnotou. Pokud vnější objekt zaniká společně s vnitřním, mluvíme o kompozici v užším smyslu, pokud vnitřní objekt může existovat samostatně, o agregaci.

## Shrnutí

**Automatické vlastnosti** zkracují zápis, protože kompilátor vytvoří pole sám a lze jim přidělit výchozí hodnotu i omezený přístup. **Init-only vlastnosti** (`init`) lze nastavit pouze při vytváření objektu, a pomáhají tak vytvářet neměnné objekty. **Vnořené třídy** ukrývají pomocné typy uvnitř vnější třídy. **`NullReferenceException`** vzniká při použití odkazu s hodnotou `null` a předchází jí se kontrolami a operátory `?.` a `??`. **Kompozice** vyjadřuje vztah „má“, kdy objekt obsahuje jiné objekty jako své části.
