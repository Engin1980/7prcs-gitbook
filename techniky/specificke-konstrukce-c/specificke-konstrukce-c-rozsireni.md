# Specifické konstrukce C# - rozšíření

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](./) a není nezbytným minimem. Jde o přehled dalších jazykových prvků, se kterými se v praxi často setkáte při čtení cizího kódu. Každý je představen stručně, aby bylo jasné, co dělá a kdy se hodí.

## Lokální funkce (Local Functions)

**Lokální funkce** je funkce deklarovaná uvnitř jiné metody. Je viditelná pouze v ní a má přístup k jejím proměnným. Hodí se pro pomocnou logiku, kterou nechceme zveřejňovat ani na úrovni `private`.

```csharp
static int SumOfSquares(int[] numbers)
{
    int sum = 0;
    foreach (int c in numbers) sum += Square(c);
    return sum;

    static int Square(int x) => x * x;
}
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Lokální funkce](https://learn.microsoft.com/cs-cz/dotnet/csharp/programming-guide/classes-and-structs/local-functions).
{% endhint %}

## Expression-bodied members

Členy, jejichž tělo je jediný výraz, lze zapsat pomocí `=>` místo složených závorek. Platí pro metody, vlastnosti, konstruktory i indexery.

```csharp
class Circle
{
    public double Radius { get; init; }
    public double Area => Math.PI * Radius * Radius;           // vlastnost
    public string Description() => $"Kruh o poloměru {Radius}";  // metoda
}
```

Výrazové tělo lze použít i u přístupových metod `get` a `set` vlastnosti, která má vlastní pole. V následující variantě třídy `Circle` je hodnota poloměru uložena v poli `_R` a vlastnost `R` k němu přistupuje oběma způsoby.

```csharp
class Circle
{
    private double _radius;

    public double Radius
    {
        get => _radius;                                   // výrazové tělo čtení
        set => _radius = value >= 0 ? value : 0;          // výrazové tělo zápisu s kontrolou
    }

    public double Area => Math.PI * Radius * Radius;
}

var k = new Circle { Radius = -5 };
Console.WriteLine(k.Radius);       // 0, záporný poloměr jsme nepřijali
```

Zkrácený zápis je vhodný jen pro jednoduché přístupové metody. Pokud by kontrola měla více příkazů, je čitelnější klasické tělo se složenými závorkami. Klíčové slovo `value` je i zde hodnota přiřazovaná zvenčí.

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Členy s výrazovým tělem](https://learn.microsoft.com/cs-cz/dotnet/csharp/programming-guide/statements-expressions-operators/expression-bodied-members).
{% endhint %}

## Required a init-only členy

Modifikátor **`required`** vynutí, aby byl člen nastaven při vytváření objektu. V kombinaci s `init` tak zajistí povinné a po vytvoření neměnné vlastnosti.

```csharp
class User
{
    public required string Login { get; init; }
    public string? Email { get; init; }
}

var u = new User { Login = "eva" };
// var chyba = new User();   // chyba kompilace, chybí Login
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Modifikátor required](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/keywords/required), [Přístupová metoda init](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/keywords/init).
{% endhint %}

## Property patterns

**Vzor vlastností** porovnává hodnoty vlastností objektu přímo ve vzoru.

```csharp
static string Kind(User u) => u switch
{
    { Email: null } => "bez e-mailu",
    { Email: var e } when e.EndsWith("@firma.cz") => "interní",
    _ => "externí"
};
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Vzory vlastností](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/patterns).
{% endhint %}

## Primary constructors

**Primární konstruktor** uvede parametry konstruktoru přímo za názvem třídy a ty jsou pak dostupné v celém těle. Zkracuje zápis tříd, které jen ukládají předané hodnoty.

```csharp
class Person(string name, int age)
{
    public string Name { get; } = name;
    public int Age => age;
}
```

Pro srovnání uvádíme tutéž třídu zapsanou klasicky, s vlastním konstruktorem, a pak s primárním konstruktorem:

```csharp
// před: klasický konstruktor
class ClassicPerson
{
    public string Name { get; }
    public int Age { get; }

    public ClassicPerson(string name, int age)
    {
        Name = name;
        Age = age;
    }
}

// po: primární konstruktor
class Person(string name, int age)
{
    public string Name { get; } = name;
    public int Age { get; } = age;
}
```

Parametry primárního konstruktoru jsou dostupné v celém těle třídy, nejen v inicializátorech vlastností. Pokud je použijeme v metodě, kompilátor je uloží do skrytých **polí** a chovají se jako soukromé členy třídy. Nejsou ale veřejně viditelné a na rozdíl od polí `readonly` je lze měnit.

```csharp
class Ticker(int start)
{
    public int Next() => start++;                 // start se chová jako pole třídy
    public string Description() => $"Příští hodnota: {start}";
}

var c = new Ticker(10);
Console.WriteLine(c.Next());    // 10
Console.WriteLine(c.Description());    // Příští hodnota: 11
// Console.WriteLine(c.start); // chyba kompilace, parametr není veřejný člen
```

Pokud potřebujeme z hodnoty veřejnou vlastnost, přiřadíme ji ve vlastnosti, jak jsme ukázali výše. V `record` vzniknou vlastnosti z parametrů primárního konstruktoru automaticky.

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Primární konstruktory](https://learn.microsoft.com/cs-cz/dotnet/csharp/whats-new/tutorials/primary-constructors).
{% endhint %}

## File-scoped namespaces

Zápis `namespace Projekt;` bez složených závorek platí pro celý soubor a ušetří jednu úroveň odsazení.

```csharp
namespace MyApp;

class Program { }
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Klíčové slovo namespace](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/keywords/namespace).
{% endhint %}

## Global using directives

Příkaz `global using System.Text;` v libovolném souboru zpřístupní jmenný prostor v celém projektu. Šablony projektů používají _implicit usings_, které jsou jejich automatickou verzí.

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Direktiva using](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/keywords/using-directive).
{% endhint %}

## Using declarations

**Deklarace using** bez bloku uvolní prostředek na konci aktuálního bloku, takže ušetří odsazení.

```csharp
public void PrintIt () {
  using var file = new StreamReader("data.txt");
  Console.WriteLine(file.ReadLine());
  // soubor se uvolní na konci bloku
}
// zde již proměnná "file" neexistuje a připojený soubor je korektně uzavřen
```

Pro srovnání uvádíme zápis klasického příkazu `using` s blokem a pak stejný kód s deklarací `using`:

```csharp
// s blokem: prostředek se uvolní na konci bloku
public void ReadFirstLine()
{
    using (var file = new StreamReader("data.txt"))
    {
        Console.WriteLine(file.ReadLine());
    }   // zde se soubor uzavře
}

// bez bloku: prostředek se uvolní na konci metody
public void ReadFirstLineShort()
{
    using var file = new StreamReader("data.txt");
    Console.WriteLine(file.ReadLine());
}   // zde se soubor uzavře
```

Obě metody se chovají stejně. Deklarace ušetří jednu úroveň odsazení, ale prostředek se uvolní až na konci obsahujícího bloku, a ne dříve. Pokud potřebujeme uvolnit soubor dřív, než metoda skončí, použijeme blok.

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Příkaz a deklarace using](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/statements/using).
{% endhint %}

## Alias directives

Klíčové slovo `using` lze použít i k vytvoření **aliasu** pro dlouhý název typu nebo jmenný prostor.

```csharp
using StringList = System.Collections.Generic.List<string>;
using Point = (int X, int Y);

StringList s = new();
Point b = (1, 2);
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Direktiva using a aliasy](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/keywords/using-directive).
{% endhint %}

## Partial classes, partial methods a partial properties

Klíčové slovo **`partial`** dovoluje rozdělit definici typu mezi více souborů. Využívá se zejména u automaticky generovaného kódu, například u formulářů ve WinForms, kdy jeden soubor generuje návrhář a druhý píše programátor. Metody a vlastnosti lze deklarovat v jednom souboru a implementovat v druhém. Kompilátor potom při zpracován oba/všechny soubory složí do jedné deklarace typu.

```csharp
// soubor Person.Data.cs
partial class Person { public string Name { get; set; } = ""; }

// soubor Person.Chovani.cs
partial class Person { public void Greeting() => Console.WriteLine(Name); }
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Částečné typy](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/keywords/partial-type), [Částečné členy](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/keywords/partial-member).
{% endhint %}

## Ref returns a ref locals

Metoda může vrátit **odkaz** na proměnnou místo kopie hodnoty (`ref return`) a volající jej uloží do lokální referenční proměnné (`ref local`). Změna provedená přes tento odkaz se projeví v původním úložišti. Používá se při optimalizaci výkonu, běžně ho nepotřebujeme.

```csharp
static ref int Find(int[] array, int index) => ref array[index];

int[] data = { 1, 2, 3 };
ref int element = ref Find(data, 1);
element = 99;
Console.WriteLine(data[1]);   // 99
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Návratové hodnoty ref a lokální proměnné ref](https://learn.microsoft.com/cs-cz/dotnet/csharp/programming-guide/classes-and-structs/ref-returns).
{% endhint %}

## Klíčové slovo dynamic

Proměnná typu **`dynamic`** obchází kontrolu typů při překladu a všechny členy se vyhodnocují až za běhu. Pokud člen neexistuje, nastane výjimka za běhu. Používá se při spolupráci s dynamickými jazyky nebo COM, jinak se mu vyhýbáme, protože přicházíme o výhody statického typování.

```csharp
dynamic x = "text";
Console.WriteLine(x.Length);   // 4, ověří se za běhu
x = 42;
Console.WriteLine(x + 1);      // 43
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Použití typu dynamic](https://learn.microsoft.com/cs-cz/dotnet/csharp/advanced-topics/interop/using-type-dynamic).
{% endhint %}

## Discard operator (\_)

**Zahazovací proměnná** `_` slouží k ignorování hodnoty, kterou nepotřebujeme, například výstupního parametru nebo části rozkladu.

```csharp
if (int.TryParse("123", out _))
{
    Console.WriteLine("Je to číslo.");
}
var (title, _) = ("Eva", 30);
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Discards](https://learn.microsoft.com/cs-cz/dotnet/csharp/fundamentals/functional/discards).
{% endhint %}

## Target-typed new expressions

Pokud je typ znám z kontextu, lze jej za `new` vynechat.

```csharp
List<string> list = new();
Person o = new() { Name = "Eva" };
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Operátor new](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/new-operator).
{% endhint %}

## Default literals a default expressions

Výraz **`default`** vrací výchozí hodnotu typu: 0 pro čísla, `false` pro `bool` a `null` pro referenční typy.

```csharp
int a = default;              // 0
string? s = default;          // null
var b = default(DateTime);    // 1. 1. 0001
```

Použív se často u generických typů, v nichž chceme vytvořit instanci od generického parametru `T` , u kterého v době psaní kód neznáme konkrétní typ.

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Operátor default](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/default).
{% endhint %}

## Caller Information Attributes

**Atributy informací o volajícím** doplní do volitelných parametrů název metody, soubor a řádek, odkud byla metoda zavolána. Hodí se pro logování a ladění.

```csharp
static void Log(string message,
    [CallerMemberName] string method = "",
    [CallerLineNumber] int line = 0)
{
    Console.WriteLine($"{method}:{line} {message}");
}
```

Atributy jsou ve jmenném prostoru `System.Runtime.CompilerServices`. Při volání `Log("Start")` z metody `Main` se vypíše například `Main:12 Start`.

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Atributy Caller Information](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/attributes/caller-information).
{% endhint %}

## Shrnutí

**Lokální funkce** a **lambda výrazy** zapisují menší funkce přímo do kódu, **členy s výrazovým tělem** zkracují jednoduché metody a vlastnosti. Modifikátor `required` a vlastnosti `init` pomáhají vytvářet povinná a neměnná data. **Property patterns** porovnávají vlastnosti objektu, **primární konstruktory** zkracují zápis tříd. **File-scoped namespaces**, **global using**, **using declarations** a **aliasy** zjednodušují strukturu souborů. **Partial** rozděluje typ do více souborů, **ref return** vrací odkazy na úložiště a **dynamic** odkládá kontrolu typů na běh. **Discard** `_`, **target-typed new** a výraz `default` zkracují zápis. Záznamy a `with`, `checked` a `unchecked` jsme již poznali v dřívějších kapitolách a atributy **Caller Information** doplňují informace o volajícím.
