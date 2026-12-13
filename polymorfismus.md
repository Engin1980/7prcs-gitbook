# Polymorfismus

**Polymorfismus** (_polymorphism_, doslova „mnohotvarost“) je schopnost zacházet s objekty různých typů jednotným způsobem a nechat každý z nich reagovat podle vlastní podoby. Je to třetí pilíř objektově orientovaného programování, který s dědičností a rozhraními úzce souvisí. Principy znáte z jiných jazyků, a proto se podíváme zejména na to, jak se v C# projevuje. V kapitole si vysvětlíme princip polymorfismu a jeho dvě základní podoby, polymorfismus založený na dědičnosti a na rozhraních. Odlišíme přetěžování metod od přepisování, vysvětlíme virtuální volání a pozdní vazbu a ukážeme, jak bezpečně zjistit skutečný typ objektu pomocí `is` a `as` a jak přetypovávat. Závěrem stručně zmíníme polymorfismus v kolekcích, návrhové vzory a Liskovové princip substituce.

## Princip polymorfismu

Polymorfismus znamená, že kód napsaný pro obecný typ funguje i pro všechny jeho konkrétní podoby. Kód, který pracuje s typem `Animal`, nemusí vědět, zda je to pes, nebo kočka, a přesto se při volání zavolá správné chování. Díky tomu lze program rozšiřovat novými typy, aniž bychom museli měnit stávající kód, který s nimi pracuje.

## Polymorfismus prostřednictvím dědičnosti

První podoba využívá dědičnost a virtuální metody, které jsme poznali v předchozí kapitole. Odvozená třída přepíše virtuální metodu předka a při volání přes proměnnou typu předka se použije verze odpovídající skutečnému typu objektu.

```csharp
abstract class Shape
{
    public abstract double Area();
}

class Circle : Shape
{
    public double Radius { get; init; }
    public override double Area() => Math.PI * Radius * Radius;
}

class Square : Shape
{
    public double A { get; init; }
    public override double Area() => A * A;
}

Shape[] shapes = { new Circle { Radius = 1 }, new Square { A = 2 } };
foreach (Shape t in shapes)
{
    Console.WriteLine(t.Area());   // 3,14159..., 4
}
```

Cyklus pracuje pouze s typem `Shape`, ale každé volání `Content` provede kód příslušné třídy. Kdybychom přidali třetí tvar, cyklus by zůstal beze změny.

## Polymorfismus prostřednictvím rozhraní

Druhou podobou je polymorfismus přes rozhraní. Objekty nemusí mít společného předka, stačí, aby implementovaly stejné rozhraní.

```csharp
interface IPaymentMethod
{
    string Pay(decimal amount);
}

class Card : IPaymentMethod
{
    public string Pay(decimal amount) => $"Zaplaceno kartou: {amount} Kč";
}

class Cash : IPaymentMethod
{
    public string Pay(decimal amount) => $"Zaplaceno v hotovosti: {amount} Kč";
}

static void Checkout(IPaymentMethod method) =>
    Console.WriteLine(method.Pay(250m));

Checkout(new Card());      // Zaplaceno kartou: 250 Kč
Checkout(new Cash());   // Zaplaceno v hotovosti: 250 Kč
```

Metoda `Checkout` ví jen o rozhraní. Nové platební metody lze přidávat bez jakékoli změny kódu pokladny.

## Přetěžování metod

**Přetěžování** (_overloading_) znamená, že v téže třídě existuje více metod stejného názvu, které se liší **parametry** (počtem nebo typy). Kompilátor vybere vhodnou variantu už při překladu podle argumentů volání. Samotný návratový typ k odlišení nestačí.

```csharp
class Calculator
{
    public int AddUp(int a, int b) => a + b;
    public double AddUp(double a, double b) => a + b;
    public int AddUp(int a, int b, int c) => a + b + c;
}

var k = new Calculator();
Console.WriteLine(k.AddUp(1, 2));        // 3, vybrána verze s int
Console.WriteLine(k.AddUp(1.5, 2.5));    // 4, verze s double
Console.WriteLine(k.AddUp(1, 2, 3));     // 6, verze se třemi parametry
```

Příkladem z knihovny je `Console.WriteLine`, která existuje v mnoha variantách pro různé typy argumentů.

## Přepisování metod

**Přepisování** (_overriding_) je změna chování zděděné virtuální metody v odvozené třídě pomocí klíčového slova `override`. Metoda má stejný název i parametry jako v předkovi. Zatímco přetěžování nabízí více variant téže operace v jedné třídě, přepisování nahrazuje chování zděděné z předka.

## Rozdíl mezi overloading a overriding

Oba pojmy se snadno pletou. Rozdíl shrnuje následující tabulka.

| Vlastnost                  | Přetěžování (_overloading_)  | Přepisování (_overriding_)            |
| -------------------------- | ---------------------------- | ------------------------------------- |
| Kde                        | v jedné třídě                | v odvozené třídě                      |
| Podpis metody              | různé parametry              | stejný podpis                         |
| Klíčové slovo              | žádné                        | `virtual` / `override`                |
| Výběr varianty             | při překladu podle argumentů | za běhu podle skutečného typu objektu |
| Souvislost s polymorfismem | ne                           | ano                                   |

Za polymorfismus v užším smyslu se považuje právě přepisování, protože výběr metody se děje až za běhu.

## Virtuální volání metod a pozdní vazba

U virtuálních metod rozhoduje o tom, která verze se zavolá, **skutečný typ objektu**, nikoli deklarovaný typ proměnné. Běhové prostředí vyhledá správnou metodu v době volání pomocí tabulky virtuálních metod. Hovoříme o **virtuálním volání** a o **pozdní vazbě** (_late binding_), protože propojení volání s konkrétní implementací nastane až za běhu. Naproti tomu u přetížených metod a nevirtuálních metod proběhne **časná vazba** (_early binding_) už při překladu.

```csharp
class Animal
{
    public virtual string Sound() => "...";
    public string Kind() => "Zvíře";           // nevirtuální
}

class Dog : Animal
{
    public override string Sound() => "Haf";
    public new string Kind() => "Pes";         // skrývá, nepřepisuje
}

Animal z = new Dog();
Console.WriteLine(z.Sound());   // Haf, rozhoduje skutečný typ objektu
Console.WriteLine(z.Kind());    // Zvíře, rozhoduje typ proměnné
```

Metoda `Sound` je virtuální a zavolá se verze psa. Metoda `Kind` virtuální není, takže se použije verze podle typu proměnné `Animal`. Právě proto se u metod, které mají být polymorfní, používá `virtual` a `override`.

```mermaid
flowchart LR
    A["Volání z.Sound()"] --> B{"Skutečný typ objektu?"}
    B -->|"Dog"| C["Dog.Sound()"]
    B -->|"Cat"| D["Cat.Sound()"]
```

## Typová kontrola pomocí is

Pokud držíme odkaz typu předka, ale potřebujeme zjistit, zda jde o konkrétnější typ, použijeme operátor **`is`**. Vrátí `true`, pokud je objekt daného typu nebo typu z něj odvozeného. Lze jej spojit s deklarací proměnné, která se naplní už přetypovanou hodnotou.

```csharp
Animal z = new Dog();

if (z is Dog dog)
{
    Console.WriteLine("Je to pes: " + dog.Sound());   // proměnná pes je typu Dog
}

Console.WriteLine(z is Animal);   // True, pes je také zvíře
Console.WriteLine(z is not null); // True
```

Zápis `z is Dog dog` v jednom kroku zkontroluje typ a vytvoří proměnnou `dog`, kterou lze v následujícím bloku použít bez dalšího přetypování. Obecnější porovnání se vzory si ukážeme v kapitole o specifických konstrukcích [#pattern-matching](techniky/specificke-konstrukce-c/#pattern-matching "mention").

## Přetypování pomocí as a explicitní konverze

Přetypování z odvozeného typu na předka (**upcasting**) je vždy bezpečné a provádí se automaticky. Opačný směr (**downcasting**) vyžaduje explicitní zápis. Pokud objekt požadovaného typu není, závorkové přetypování vyvolá výjimku `InvalidCastException`. Operátor **`as`** v takovém případě bezpečně vrátí `null`.

```csharp
Animal z = new Cat();

Dog? a = z as Dog;          // null, objekt není pes
Console.WriteLine(a == null);   // True

// Dog b = (Dog)z;          // InvalidCastException za běhu

Animal other = new Dog();
Dog c = (Dog)other;          // v pořádku, objekt skutečně je pes
```

Operátor `as` funguje pouze u referenčních a nullable typů a po jeho použití musíme zkontrolovat, zda výsledek není `null`. Pokud si zkontrolujeme typ rovnou, je často praktičtější použít `is` s deklarací proměnné.

{% hint style="info" %}
Potřeba častého přetypovávání může být signálem špatného návrhu. Ve správně navrženém polymorfním kódu by obvykle stačilo volat virtuální metodu, aniž bychom zjišťovali skutečný typ.
{% endhint %}

## Další možnosti

**Polymorfismus v kolekcích** znamená, že do kolekce typu předka nebo rozhraní lze vkládat objekty různých odvozených typů a zpracovávat je jednotně, jak jsme viděli u polí tvarů a seznamů osob. Polymorfismus je základem mnoha **návrhových vzorů** (strategie, továrna, pozorovatel), které se opírají o rozhraní a virtuální metody.

**Liskovové princip substituce** (_Liskov Substitution Principle_, LSP) říká, že všude, kde použijeme předka, musí jít bez narušení správnosti programu použít i potomka. Dědičnost proto smí rozšiřovat chování, ale nesmí porušovat to, co předek slibuje. Klasický problém je třída `Square` odvozená od `Rectangle`, u které nastavení šířky nechtěně mění i výšku. Takový potomek předka nenahradí a LSP porušuje. Polymorfismus a návrh aplikací jsou proto spojeny: dobrý návrh stavíme na malých rozhraních a abstrakcích, na kterých závisí zbytek kódu, a konkrétní implementace lze měnit.

## Shrnutí

**Polymorfismus** umožňuje zacházet s různými typy jednotně a nechat každý reagovat po svém. Realizuje se **dědičností** (virtuální metody a `override`) i **rozhraními**. **Přetěžování** nabízí v jedné třídě více verzí metody s různými parametry a vybírá se při překladu, zatímco **přepisování** nahrazuje chování zděděné metody a vybírá se za běhu podle skutečného typu objektu (**virtuální volání**, **pozdní vazba**). Skutečný typ zjišťujeme operátorem **`is`**, přetypovat lze zápisem `(Kind)` nebo bezpečně operátorem **`as`**, který při neúspěchu vrací `null`. Mezi další možnosti patří polymorfní kolekce, návrhové vzory a Liskovové princip substituce.
