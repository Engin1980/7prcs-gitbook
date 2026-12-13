# Dědičnost

**Dědičnost** (_inheritance_) umožňuje vytvořit nový typ na základě existujícího, přebrat jeho vlastnosti a chování a doplnit je nebo upravit. Princip znáte z objektově orientovaného programování, například z Javy, proto jej zde nebudeme vysvětlovat od začátku a soustředíme se na to, jak se dědičnost zapisuje a jak se chová v C#. Ukážeme si deklaraci dědičnosti, klíčová slova `base` a `protected` a způsob, jakým se volají konstruktory v hierarchii tříd. Dále se podíváme na virtuální metody (`virtual`), jejich přepisování (`override`) a na abstraktní třídy a metody. V závěru stručně zmíníme další možnosti, jako je skrývání členů, zapečetěné třídy nebo kompozice jako alternativa dědičnosti.

## Objektově orientované programování (OOP)

**Objektově orientované programování** je způsob psaní programů jako souhrnu spolupracujících objektů, které sdružují data a operace s nimi. Stojí na čtyřech pilířích: **zapouzdření** (skrývání vnitřních detailů), **dědičnost** (znovupoužití a rozšiřování typů), **polymorfismus** (jednotné zacházení s různými typy) a **abstrakce** (soustředění se na podstatné). Předpokládáme, že tyto pojmy znáte, a zde se zaměříme na dědičnost. Zapouzdření jsme si ukázali v kapitole o datových typech [Datové typy](https://app.gitbook.com/s/-MI46YoXJo55_8s_God6/datove-typy "mention"), polymorfismu se věnujeme v kapitole [polymorfismus.md](polymorfismus.md "mention").

## Deklarace dědičnosti

Dědičnost se zapisuje dvojtečkou za názvem třídy. Třída, ze které se dědí, je **základní třída** (_base class_, předek), třída dědící je **odvozená třída** (_derived class_, potomek). C# podporuje pouze **jednoduchou dědičnost**: třída může mít nejvýše jednoho přímého předka, ale může implementovat libovolný počet rozhraní (viz kapitola [rozhrani.md](rozhrani.md "mention")). Pokud předka neuvedeme, třída dědí implicitně od typu `object`.

```csharp
class Animal
{
    public string Name { get; set; } = "";

    public void Breathe()
    {
        Console.WriteLine($"{Name} dýchá.");
    }
}

class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine($"{Name} štěká.");
    }
}

var dog = new Dog { Name = "Rex" };
dog.Breathe();   // zděděná metoda
dog.Bark();   // vlastní metoda
```

Třída `Dog` zdědila vlastnost `Name` i metodu `Breathe` a přidala vlastní metodu `Bark`. Instanci potomka lze použít všude, kde se očekává předek, protože každý pes je zvíře.

```mermaid
flowchart TB
    O["object"] --> Z["Animal"]
    Z --> P["Dog"]
    Z --> K["Cat"]
```

## Klíčové slovo "base"

Klíčové slovo **`base`** odkazuje na základní třídu z kódu odvozené třídy. Používá se k volání metody předka, kterou potomek upravuje, nebo k volání konstruktoru předka (viz dále).

```csharp
class Animal
{
    public virtual void Introduce()
    {
        Console.WriteLine("Jsem zvíře.");
    }
}

class Dog : Animal
{
    public override void Introduce()
    {
        base.Introduce();               // nejprve provede kód předka
        Console.WriteLine("A jsem pes.");
    }
}
```

Metoda `Introduce` psa nejprve zavolá verzi předka a poté přidá vlastní výpis. Vysvětlení slov `virtual` a `override` následuje v dalších oddílech.

## Klíčové slovo "protected"

Modifikátor přístupu **`protected`** zpřístupní člen ve třídě samotné a v jejích potomcích, ale ne zvenčí. Je tedy mezistupněm mezi `private` (jen vlastní třída) a `public` (kdokoliv).

```csharp
class Employee
{
    protected decimal baseValue = 30000;
}

class Manager : Employee
{
    public decimal Salary() => baseValue * 2;    // přístup z potomka je povolen
}

// new Employee().baseValue;                 // chyba kompilace, zvenčí není dostupné
```

Potomek má k poli `baseValue` přístup, ale kód mimo hierarchii ne. Doporučení je neposkytovat potomkům více, než je nutné, a raději využívat chráněné metody a nabízet pro přístup zvenku pro potomka vlastnosti než pole (field).

## Konstruktor v dědičnosti

### Volání konstruktoru předka

Konstruktory se nedědí, ale při vytvoření objektu se vždy zavolají postupně: nejprve konstruktor předka, potom konstruktor potomka. Pokud předek nabízí bezparametrický konstruktor, volá se automaticky. Pokud má pouze konstruktor s parametry, musí jej potomek zavolat explicitně pomocí `: base(...)` v hlavičce svého konstruktoru.

```csharp
class Animal
{
    public string Name { get; }

    public Animal(string name)
    {
        Name = name;
        Console.WriteLine("Konstruktor Animal");
    }
}

class Dog : Animal
{
    public string Breed { get; }

    public Dog(string name, string breed) : base(name)
    {
        Breed = breed;
        Console.WriteLine("Konstruktor Dog");
    }
}

var rex = new Dog("Rex", "Vlčák");
// Konstruktor Animal
// Konstruktor Dog
```

Výpis ukazuje pořadí: nejprve se provede konstruktor předka, který inicializuje jméno, a teprve poté konstruktor potomka. Pokud bychom v hlavičce `: base(name)` vynechali, kompilátor ohlásí chybu, protože třída `Animal` bezparametrický konstruktor nemá.

## Virtuální metody a přepisování

Aby potomek mohl změnit chování metody předka, musí být metoda v předkovi označena **`virtual`**. Potomek ji pak **přepíše** klíčovým slovem **`override`**. V C# je to na rozdíl od Javy nutné výslovně: metody nejsou ve výchozím stavu virtuální a bez `virtual` je přepisovat nelze.

```csharp
class Animal
{
    public virtual string Sound() => "...";
}

class Dog : Animal
{
    public override string Sound() => "Haf";
}

class Cat : Animal
{
    public override string Sound() => "Mňau";
}

Animal[] animals = { new Dog(), new Cat(), new Animal() };
foreach (Animal z in animals)
{
    Console.WriteLine(z.Sound());   // Haf, Mňau, ...
}
```

Proměnná `z` je typu `Animal`, ale zavolá se verze metody podle skutečného typu objektu. Tomuto chování, **polymorfismu**, se věnuje samostatná kapitola [polymorfismus.md](polymorfismus.md "mention").

{% hint style="warning" %}
Častá chyba přechodu z Javy: zapomenutí `virtual` v předkovi nebo `override` v potomkovi. Bez `override` kompilátor vydá varování, že metoda předka je skryta (viz dále).
{% endhint %}

## Abstraktní třídy a metody

**Abstraktní třída** (`abstract class`) je třída, ze které nelze vytvořit instanci. Slouží jako společný základ pro odvozené třídy a může obsahovat běžné členy i **abstraktní metody**. Abstraktní metoda nemá tělo a její implementaci musí poskytnout každý konkrétní potomek pomocí `override`. Vyjadřuje tak povinnost, kterou potomek musí splnit.

```csharp
abstract class Shape
{
    public string Title { get; set; } = "";

    public abstract double Area();                    // bez těla

    public void Print()
    {
        Console.WriteLine($"{Title}: {Area()}");
    }
}

class Rectangle : Shape
{
    public double A { get; set; }
    public double B { get; set; }

    public override double Area() => A * B;
}

// var t = new Shape();   // chyba kompilace, abstraktní třídu nelze vytvořit
var o = new Rectangle { Title = "Obdélník", A = 3, B = 4 };
o.Print();   // Obdélník: 12
```

Metoda `Print` je společná všem tvarům a využívá metodu `Content`, kterou každý tvar definuje po svém. Abstraktní třídu používáme, když předek představuje obecný pojem, jehož instance nedává smysl.

{% hint style="info" %}
Abstraktní metodu typicky vytvářite v situaci, kdy zjistíte, že potřebujete zajistit, aby potomci měli všichni společnou metodu (proto ji definujete v předkovi), ale pak nevíte, co do ní napsat, protože smysluplný kód jí dá právě až potomek.

Tehdy metodu definujeme jako abstraktní. A díky tomu definujeme jako abstraktní třídu (protože abstraktní metoda může být jen v abstraktní třídě).
{% endhint %}

## Další možnosti

Pokud použijeme dědičnost komplexněji, vyplatí se znát několik dalších konstrukcí.&#x20;

**Řetězení konstruktorů** v téže třídě umožňuje jednomu konstruktoru zavolat jiný pomocí `: this(...)`, čímž se vyhneme opakování kódu.&#x20;

Zápis `new` u členu **skryje** člen předka: nejde o přepsání, a volaná verze se proto určí podle typu proměnné, nikoli objektu. Takovému řešení se obvykle vyhýbáme, protože je matoucí.

Klíčové slovo **`sealed`** u třídy zakáže další dědění a u přepsané metody zakáže další přepisování. Je vhodné pro třídy, které nejsou určeny k rozšiřování (například `string` je zapečetěný).&#x20;

Dědičnost může být **víceúrovňová**, tedy `Dog` dědí od `Savec`, ten od `Animal`, přičemž potomek získává členy všech předků. K členům základní třídy se dostaneme pomocí `base`, nebo přetypováním na typ předka.

Dědičnost zavádí silnou vazbu mezi třídami, a proto se někdy hodí upřednostnit **kompozici** (vztah „má“) před dědičností (vztah „je“). Dědičnost volíme tehdy, když potomek skutečně _je_ speciálním případem předka a může jej plně nahradit. Pokud potřebujeme jen využít cizí funkčnost, zvolíme kompozici, jak jsme si ukázali v kapitole o referenčních typech.

```csharp
class Person
{
    public string Name { get; }

    public Person() : this("Neznámý") { }          // řetězení konstruktorů
    public Person(string name) { Name = name; }
}

sealed class Student : Person { }
// class Doktorand : Student { }   // chyba kompilace, Student je zapečetěný
```

## Shrnutí

**Dědičnost** zapisujeme dvojtečkou (`class Dog : Animal`) a C# povoluje pouze jednoho přímého předka. Klíčové slovo **`base`** odkazuje na předka a `protected` zpřístupňuje členy potomkům. Konstruktory se nedědí, ale volají se v pořadí od předka k potomkovi a konstruktor předka s parametry zavoláme pomocí `: base(...)`. Metody, které lze upravit, musí být **`virtual`** a potomek je přepíše pomocí **`override`**. **Abstraktní třída** nelze instanciovat a může obsahovat **abstraktní metody** bez těla, které musí potomci implementovat. Mezi další možnosti patří řetězení konstruktorů (`this`), skrývání členů (`new`), zapečetění (`sealed`), víceúrovňová dědičnost a úvaha, zda místo dědičnosti nepoužít kompozici.
