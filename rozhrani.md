# Rozhraní

Dědičnost jsme omezili na jednoho předka, ale často potřebujeme vyjádřit, že se dva nesouvisející typy umějí chovat stejně. Například třída `Car` i třída `Airplane` umějí „jet“, ale nemají společného předka, který by tuto schopnost definoval. K tomu slouží **rozhraní** (_interface_): čistý popis toho, co typ nabízí, bez toho, jak to dělá. V této kapitole si ukážeme, k čemu rozhraní slouží, jak se deklaruje a implementuje, jak se používá a jak lze jedním typem implementovat rozhraní více. Porovnáme je s abstraktní třídou a ukážeme, jak rozhraní umožňuje zacházet s různými objekty jednotně. Závěrečná část stručně přibližuje explicitní implementaci, výchozí implementace metod a dědičnost rozhraní.

## Princip rozhraní

**Rozhraní** je **kontrakt**, tedy smlouva, která určuje, jaké členy musí typ nabízet, aniž by předepisovala jejich implementaci. Kdo rozhraní implementuje, slibuje, že všechny jeho členy poskytne. Kdo rozhraní používá, nemusí vědět, o jaký konkrétní typ jde, stačí mu, že splňuje smlouvu. Díky tomu lze kód psát obecně a konkrétní typy snadno vyměňovat.

## Deklarace rozhraní

Rozhraní deklarujeme klíčovým slovem `interface`. Podle konvence jeho název začíná velkým písmenem `I`. Členy (metody, vlastnosti, události, indexery) se uvádějí pouze jako hlavičky bez těla a jsou implicitně veřejné.

```csharp
interface INamed
{
    string Name { get; }
    string Introduce();
}
```

Rozhraní `INamed` předepisuje vlastnost `Name` a metodu `Introduce`. Nemá žádná pole a nelze z něj vytvářet instance.

## Implementace rozhraní

Třída rozhraní **implementuje** tak, že jej uvede za dvojtečkou a poskytne všechny jeho členy jako veřejné. Pokud některý člen chybí, kompilátor ohlásí chybu.

```csharp
class Student : INamed
{
    public string Name { get; }

    public Student(string name)
    {
        Name = name;
    }

    public string Introduce() => $"Jsem student {Name}.";
}

class Teacher : INamed
{
    public string Name { get; }

    public Teacher(string name)
    {
        Name = name;
    }

    public string Introduce() => $"Jsem učitel {Name}.";
}
```

Obě třídy splňují stejný kontrakt, ale každá ho implementuje po svém. Společného předka (ve smyslu třídy) přitom nepotřebují.

## Použití rozhraní

Proměnná může mít **typ rozhraní** a odkazovat na libovolný objekt, který toto rozhraní implementuje. Rozhraní tak používáme jako typ parametrů, návratových hodnot nebo prvků kolekcí.

```csharp
static void Greeting(INamed person)
{
    Console.WriteLine(person.Introduce());
}

INamed a = new Student("Eva");
INamed b = new Teacher("Jan");

Greeting(a);   // Jsem student Eva.
Greeting(b);   // Jsem učitel Jan.
```

Metoda `Greeting` nezná konkrétní třídu. Pracuje jen s tím, co slibuje rozhraní, a proto ji lze použít pro libovolný typ, který rozhraní implementuje, včetně těch, které vzniknou později.

```mermaid
flowchart TB
    I["«interface» INamed"]
    S["Student"] -.->|"implementuje"| I
    U["Teacher"] -.->|"implementuje"| I
```

## Vícenásobná implementace rozhraní

Zatímco dědit lze pouze od jedné třídy, rozhraní může typ implementovat **libovolný počet**. Rozhraní se uvádějí za dvojtečkou oddělená čárkou, případně až za předkem.

```csharp
interface IFlyer { void Fly(); }
interface IManufacturer { string Brand { get; } }

class Drone : IFlyer, IManufacturer
{
    public string Brand => "DJI";
    public void Fly() => Console.WriteLine("Dron letí.");
}
```

Třída `Drone` tak splňuje dva kontrakty najednou. Tím se v C# obchází nepřítomnost vícenásobné dědičnosti.

{% hint style="info" %}
Pokud chceme zároveň dědit i zároveň implementovat rozhraní, za dvojtečkou musí být nejdříve uvedena třída-předek, potom oddělené čárkami požadovaná rozhraní.
{% endhint %}

## Rozdíl mezi rozhraním a abstraktní třídou

Obě konstrukce popisují, co potomek musí nabídnout, ale liší se ve významu i možnostech.

| Vlastnost          | Rozhraní                                | Abstraktní třída          |
| ------------------ | --------------------------------------- | ------------------------- |
| Počet na typ       | libovolný                               | nejvýše jedna             |
| Stav (pole)        | nemá                                    | může mít                  |
| Konstruktor        | nemá                                    | může mít                  |
| Implementace metod | zpravidla ne (viz výchozí implementace) | ano, i částečná           |
| Vyjadřuje          | „umí to“ (schopnost)                    | „je to“ (společný základ) |

Abstraktní třídu zvolíme, pokud potomci sdílejí společný kód a stav a tvoří přirozenou hierarchii. Rozhraní zvolíme, pokud chceme popsat schopnost, kterou mohou mít navzájem nepříbuzné typy, nebo pokud potřebujeme vícenásobnou implementaci.

## Polymorfní využití rozhraní

Díky rozhraní lze s různými objekty zacházet jednotně a nechat každý reagovat podle vlastní implementace, což je jedna z podob **polymorfismu**. Dobře se uplatňuje v kolekcích.

```csharp
var people = new List<INamed>
{
    new Student("Eva"),
    new Teacher("Jan"),
    new Student("Petr")
};

foreach (INamed human in people)
{
    Console.WriteLine(human.Introduce());
}
```

Seznam obsahuje objekty různých tříd, ale všechny je lze projít stejným kódem. Podrobněji se polymorfismu věnuje následující kapitola. Rozhraní je také základem knihovních typů: cyklus `foreach` pracuje s každým typem, který implementuje `IEnumerable<T>`, a řazení využívá `IComparable<T>`.

## Další možnosti

Pokud třída implementuje dvě rozhraní se stejně pojmenovanou metodou, lze použít **explicitní implementaci**, ve které se člen zapíše s názvem rozhraní a **dostupný je jen přes proměnnou typu rozhraní**.

```csharp
interface IA { void Print(); }
interface IB { void Print(); }

class C : IA, IB
{
    void IA.Print() => Console.WriteLine("Z rozhraní A");
    void IB.Print() => Console.WriteLine("Z rozhraní B");
}

IA a = new C();
a.Print();   // Z rozhraní A
```

Od novějších verzí C# může rozhraní obsahovat i **výchozí implementaci** metody, kterou třídy mohou, ale nemusí přepsat. Hodí se pro rozšíření stávajícího rozhraní bez nutnosti upravovat všechny jeho implementace. Rozhraní může také **dědit** od jiných rozhraní a pak požaduje i jejich členy.

```csharp
interface IGreeter
{
    string Name { get; }
    string Greeting() => $"Ahoj, {Name}!";   // výchozí implementace
}

interface IEmployee : INamed        // dědičnost rozhraní
{
    decimal Salary { get; }
}
```

Rozhraní si můžeme představit jako **kontrakt**: určuje, co smí volající od typu očekávat, a ten jej musí dodržet. Při návrhu proto dbáme na to, aby rozhraní bylo malé a soustředěné na jednu odpovědnost.

## Shrnutí

**Rozhraní** je kontrakt, který popisuje členy typu bez implementace. Deklarujeme je klíčovým slovem `interface` a pojmenováváme s písmenem `I`. Třída je **implementuje** uvedením za dvojtečkou a poskytnutím všech členů, přičemž lze implementovat libovolný počet rozhraní. Proměnná může mít typ rozhraní a odkazovat na libovolný objekt, který jej implementuje, což umožňuje psát obecný kód a využívat polymorfismus. Rozhraní popisuje schopnost a může být implementováno více rozhraní najednou, kdežto abstraktní třída představuje společný základ s kódem a stavem a dědit lze jen z jedné. Mezi další možnosti patří **explicitní implementace**, **výchozí implementace metod** a **dědičnost rozhraní**.
