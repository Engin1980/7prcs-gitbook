# Datové typy v C\#

Každá hodnota v programu má svůj **datový typ**, který určuje, jaká data může uchovávat a jaké operace s nimi lze provádět. Protože je C# staticky typovaný jazyk, kontroluje kompilátor typy už při překladu a řadu chyb tak odhalí dříve, než program spustíme. V této kapitole si ukážeme, jak se typy v C# dělí, jak se deklarují a inicializují proměnné a jaké základní typy jazyk nabízí: čísla, logické hodnoty, znaky a výčty. Podíváme se na rozsah a přesnost typů a na konverze mezi nimi. Potom vysvětlíme, z čeho se skládá vlastní typ (pole, vlastnosti, metody, konstruktory a modifikátory přístupu) a jak se liší členy statické a instanční. Předpokládáme, že principy objektově orientovaného programování znáte například z Javy, a proto se soustředíme na to, jak se realizují v C#.

## Datové typy v C\#

Typ určuje, kolik paměti hodnota zabere, jak se interpretuje a které operace jsou povolené. Součet dvou čísel dává smysl, součet dvou logických hodnot nikoli. C# nabízí **vestavěné typy** (například `int`, `double`, `bool`, `string`) a umožňuje vytvářet **vlastní typy** pomocí klíčových slov `class`, `struct`, `enum`, `interface` a `record`. Všechny typy, včetně těch vestavěných, jsou ve skutečnosti třídy nebo struktury z knihovny .NET. Klíčové slovo `int` je pouze zkratka (_alias_) pro typ `System.Int32`, `string` pro `System.String` apod. Díky společnému systému typů CTS, který jsme zmínili v rozšíření první kapitoly, jsou tyto typy společné všem jazykům .NET.

## Hodnotové a referenční typy

Typy se v C# dělí do dvou základních skupin, které se liší tím, jak uchovávají data.

* **Hodnotové typy** (_value types_) obsahují přímo vlastní hodnotu. Patří mezi ně číselné typy, `bool`, `char`, výčty `enum` a struktury `struct`. Při přiřazení se hodnota **zkopíruje**, takže obě proměnné jsou nezávislé.
* **Referenční typy** (_reference types_) uchovávají pouze **odkaz** na objekt umístěný jinde v paměti. Patří sem třídy, pole, rozhraní, delegáty a `string`. Při přiřazení se zkopíruje jen odkaz, takže obě proměnné ukazují na tentýž objekt.

```csharp
int a = 5;
int b = a;      // kopie hodnoty
b = 10;
Console.WriteLine(a);   // 5, proměnná a se nezměnila

int[] array1 = { 1, 2, 3 };
int[] array2 = array1;    // kopie odkazu, ne dat
array2[0] = 99;
Console.WriteLine(array1[0]);   // 99, obě proměnné ukazují na stejné pole
```

V prvním případě změna `b` neovlivní `a`. Ve druhém případě jsou `array1` i `array2` dva odkazy na jediné pole, a proto se změna prvku projeví v obou. Tomuto rozdílu se podrobně věnují následující dvě kapitoly o hodnotových a referenčních typech.

```mermaid
flowchart LR
    subgraph H["Hodnotový typ"]
        direction TB
        A["a: 5"]
        B["b: 5 (vlastní kopie)"]
    end
    subgraph R["Referenční typ"]
        direction TB
        C["array1 (odkaz)"] --> O["Objekt v paměti: 1, 2, 3"]
        D["array2 (odkaz)"] --> O
    end
```

{% hint style="info" %}
Pozor, že při programování v IDE nemusíme na první pohled poznat, zda pracujeme s hodnotovým nebo referenčním typem, pokud typ neznáme a nepodíváme se na jeho deklaraci.

Tato mýlka může pak mít zásadní dopady na chování aplikace.

Doporučujeme v nastavení VS změnit barvu, kterou se název typu zobrazuje v editoru kódu, abychom jako programátoři na první pohled věděli, zda pracujeme s hodnotovým nebo referenčním typem.
{% endhint %}

## Deklarace a inicializace proměnných

**Deklarace** proměnné určuje její typ a název, **inicializace** jí přiřazuje první hodnotu. Obě operace lze spojit. Lokální proměnná musí být před použitím inicializována, jinak kompilátor ohlásí chybu. Typ proměnné může kompilátor odvodit z přiřazené hodnoty pomocí klíčového slova `var`, ale typ proměnné se přitom nemění: jde o stále stejně silně typovanou proměnnou.

```csharp
int count;                  // deklarace
count = 3;                  // inicializace
double price = 12.5;         // deklarace s inicializací
var name = "Eva";          // typ string odvozen z hodnoty
int x = 1, y = 2;           // více proměnných najednou
// var neznamy;             // chyba kompilace, typ nelze odvodit
```

Klíčové slovo `var` používáme tam, kde je typ zřejmý z pravé strany přiřazení, například `var list = new List<string>();`. Pokud typ zřejmý není, je lepší jej uvést výslovně.

## Základní datové typy

### Číselné datové typy

**Celočíselné typy** se liší velikostí, a tedy rozsahem hodnot. Nejčastěji se používá `int` (32 bitů), pro velká čísla `long` (64 bitů), pro menší rozsahy `short` (16 bitů) a `byte` (8 bitů, hodnoty 0 až 255). Existují také varianty bez znaménka (`uint`, `ulong`, `ushort`) a se znaménkem pro bajt (`sbyte`).

| Typ     | Velikost | Rozsah (přibližně) |
| ------- | -------- | ------------------ |
| `byte`  | 8 bitů   | 0 až 255           |
| `short` | 16 bitů  | −32 768 až 32 767  |
| `int`   | 32 bitů  | ±2,1 miliardy      |
| `long`  | 64 bitů  | ±9,2 · 10^18       |

Přesné hodnoty rozsahu zjistíme pomocí konstant `int.MinValue` a `int.MaxValue`. Literál `long` zapisujeme s příponou `L` (`10000000000L`).

**Typy s desetinnou čárkou** jsou `float` (32 bitů, příponu `f`), `double` (64 bitů) a `decimal` (128 bitů, příponu `m`). Typy `float` a `double` jsou binární a ukládají čísla přibližně, takže jednoduché desetinné číslo, například `0,1`, neumí zapsat přesně. Typ `decimal` pracuje s desítkovou soustavou a je určen pro finanční výpočty, kde je přesnost nutná, ale je výrazně pomalejší. Typem `double` se přitom počítá nejrychleji a pro běžné vědecké a technické výpočty stačí.

```csharp
double d = 0.1 + 0.2;
Console.WriteLine(d == 0.3);        // False, binární reprezentace je přibližná

decimal m = 0.1m + 0.2m;
Console.WriteLine(m == 0.3m);       // True

Console.WriteLine(int.MaxValue);    // 2147483647
```

{% hint style="warning" %}
Čísla typu `double` neporovnáváme operátorem `==`. Při porovnání počítáme s drobnou tolerancí, například `Math.Abs(a - b) < 1e-9`. Pro peníze používáme `decimal`.
{% endhint %}

### Datový typ bool

Typ **`bool`** nabývá hodnot `true` nebo `false` a používá se v podmínkách. Na rozdíl od jazyka C se číslo nepřevádí na `bool`, takže podmínka `if (1)` je chybou kompilace. Výsledkem relačních a logických operátorů je vždy `bool`.

### Datový typ char

Typ **`char`** uchovává jeden znak v kódování UTF-16 (16 bitů). Literál zapisujeme do jednoduchých uvozovek (`'A'`), zatímco text (`string`) do dvojitých. Znak lze převést na číslo a naopak, takže `(int)'A'` je 65 a `(char)66` je `'B'`. Escape sekvence zapisujeme zpětným lomítkem, například `'\n'` je nový řádek.

{% hint style="info" %}
**Unicode** je mezinárodní standard, který přiřazuje každému znaku, písmenu i symbolu psacích systémů světa (včetně češtiny, azbuky, čínských znaků nebo emoji) jedinečné číslo, tzv. kódový bod. Kódování, například **UTF-16** použité v typu `char`, určuje, jak se tato čísla ukládají v paměti. Znaky, které se do 16 bitů nevejdou (například emoji), zabírají v `string` dva znaky `char`. Více informací najdete v [úvodu do kódování znaků](https://learn.microsoft.com/en-us/dotnet/standard/base-types/character-encoding-introduction) a na webu [unicode.org](https://home.unicode.org/).
{% endhint %}

### Datový typ enum

**Výčtový typ** (`enum`) je sada pojmenovaných celočíselných konstant. Zlepšuje čitelnost a bezpečnost, protože místo čísla 2 zapíšeme `Day.Wednesday`.

```csharp
enum Day { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

Day today = Day.Wednesday;
Console.WriteLine(today);          // Wednesday
Console.WriteLine((int)today);     // 2

if (today == Day.Saturday || today == Day.Sunday)
{
    Console.WriteLine("Víkend");
}
```

Výčet je hodnotový typ, který deklarujeme na úrovni typu, ne uvnitř metody. Přetypováním lze získat číselnou hodnotu a naopak. Výpis hodnoty výčtu vypíše její název.

Standardně se hodnoty číslují od nuly, ale lze je určit ručně.

Pokud chceme číslování přizpůsobit, zapíšeme hodnotu za název. Další hodnoty bez zápisu pak pokračují od předchozí. Český týden začíná pondělím, proto je přirozené začít jedničkou:

```csharp
enum Day { Monday = 1, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

Day today = Day.Wednesday;
Console.WriteLine(today);          // Wednesday
Console.WriteLine((int)today);     // 3, Monday = 1, Tuesday = 2, Wednesday = 3

Day fromNumber = (Day)5;
Console.WriteLine(fromNumber);        // Friday
```

Název se vypisuje stále stejně, mění se jen číselná hodnota. Číslo `5` lze přetypovat zpět na `Day`, takže dostaneme `Friday`. Hodnoty nemusí jít po sobě ani být souvislé (`Small = 10, Large = 100`), jen musí být v rámci jednoho výčtu jednoznačné.

Pokud chceme, můžeme každé položce enum přiřadit vlastní číslo; čísla by však v rámci enum typu měla být unikátní.

### Rozsah a přesnost datových typů

Každý typ má omezený rozsah. Pokud výpočet přesáhne rozsah celočíselného typu, dojde k **přetečení** (_overflow_), které se standardně neohlásí a hodnota se „převine“ na opačný konec rozsahu. Proto je při práci s velkými čísly důležité zvolit dostatečně velký typ. Typy s desetinnou čárkou mají omezenou **přesnost**, tedy počet platných číslic, a chyby zaokrouhlení se mohou při opakovaných výpočtech sčítat.

```csharp
int large = int.MaxValue;
large++;
Console.WriteLine(large);   // -2147483648, přetečení bez ohlášení chyby
```

Způsob, jak si přetečení nechat ohlásit, je popsáno v [datove-typy-v-c-rozsireni.md](datove-typy-v-c-rozsireni.md "mention").

### Implicitní a explicitní konverze datových typů

**Konverze** (_conversion_) je převod hodnoty z jednoho datového typu na jiný, například z `int` na `double` nebo z `double` na `int`. Potřebujeme ji, protože proměnná má pevný typ a výraz, ve kterém se typy míchají, musí mít jednoznačný výsledek. Konverze mohou být dvojího druhu, podle toho, zda při nich hrozí ztráta informace.

**Implicitní konverze** proběhne automaticky, pokud nemůže dojít ke ztrátě informace, například z `int` na `long` nebo z `int` na `double`. **Explicitní konverze** (přetypování, _cast_) je nutná tam, kde by ztráta nastat mohla, a zapisujeme ji typem v závorkách. Při převodu na menší typ se může hodnota zkrátit nebo se ztratí desetinná část.

```csharp
int whole = 42;
long longValue = whole;          // implicitní, bez ztráty
double fractional = whole;     // implicitní

double pi = 3.99;
int shortened = (int)pi;      // explicitní, desetinná část se odřízne
Console.WriteLine(shortened); // 3

// int chyba = pi;           // chyba kompilace, nutné přetypování
```

Přetypování `(int)3.99` číslo **nezaokrouhluje**, ale odřízne desetinnou část. Pro zaokrouhlení použijeme `Math.Round`. Převod textu na číslo není přetypování, ale volání metody, například `int.Parse("42")`. Podrobněji se mu věnuje rozšiřující část.

## Členové datových typů

Vlastní typ, nejčastěji třída, se skládá z **členů**. Zapouzdření (_encapsulation_) znamená, že vnitřní data typu skrýváme a zpřístupňujeme je řízeným způsobem pomocí metod a vlastností. Tím chráníme objekt před nesprávným použitím a můžeme později změnit vnitřní implementaci beze změny kódu, který třídu používá. Na následujícím příkladu postupně vysvětlíme jednotlivé druhy členů.

```csharp
class Account
{
    private decimal balance;                    // pole

    public string Owner { get; set; }          // vlastnost

    public Account(string owner, decimal initial) // konstruktor
    {
        Owner = owner;
        balance = initial;
    }

    public void Deposit(decimal amount)             // metoda
    {
        if (amount > 0) balance += amount;
    }

    public decimal Balance => balance;         // vlastnost jen pro čtení

    public override string ToString() {
     return $"{Owner}: {balance} Kč";
    }
}
```

### Pole

**Pole** (_field_) je proměnná deklarovaná přímo uvnitř třídy, která uchovává stav objektu. V našem příkladu je to `balance`. Pole obvykle deklarujeme jako `private`, takže zvenčí není dostupné a přístup k němu zajišťují vlastnosti a metody.

{% hint style="warning" %}
Pozor na odlišení pojmů pole:

* pole (angl. field) popisuje člena datového typu, který se používá k uchovávání hodnoty;
* pole (angl. array) popisuje datový typ, do jehož proměnné lze vložit několik hodnot najednou.
{% endhint %}

### Vlastnosti, getter a setter

**Vlastnost** (_property_) je člen, který z vnějšku vypadá jako pole, ale uvnitř obsahuje kód pro čtení (`get`) a zápis (`set`). Ve světě Javy jim odpovídají dvojice metod `getX` a `setX`, v C# mají vlastní syntaxi. Zápis `{ get; set; }` je tzv. automatická vlastnost, u které kompilátor sám vytvoří skryté pole. Vlastnost lze doplnit o kontrolu hodnoty a lze také omezit přístup, například `{ get; private set; }`, nebo ji učinit pouze pro čtení.

```csharp
class Person
{
    private int age;

    public int Age
    {
        get { return age; }
        set
        {
            if (value < 0) throw new ArgumentException("Věk nesmí být záporný.");
            age = value;
        }
    }
}
```

Uvnitř `set` představuje `value` přiřazovanou hodnotu. Kód, který třídu používá, píše prostě `person.Age = 20;` a validace proběhne automaticky.

Vlastnost v této podobě, s vlastním polem a úplným tělem `get` i `set`, je nejobecnější zápis. Pole `age` je soukromé, takže jediná cesta k hodnotě vede přes vlastnost. `get` hodnotu vrací, `set` ji kontroluje a ukládá. Často ovšem žádnou kontrolu nepotřebujeme a vlastnost pouze zpřístupňuje uloženou hodnotu. Potom zápis zkrátíme na **automaticky implementovanou vlastnost**, u které kompilátor vytvoří skryté pole sám:

```csharp
class Person
{
    public string Name { get; set; } = "";    // skryté pole vytvoří kompilátor
    public int Age { get; set; }
}
```

Pokud nechceme, aby šla vlastnost zvenčí nastavit, vynecháme `set`. Vlastnost pak lze naplnit jen při deklaraci nebo v konstruktoru. Opačný případ, vlastnost jen pro zápis, se používá výjimečně: vynecháme `get` a čtení není možné. Vlastnost jen pro čtení může být také **vypočtená**, tedy bez vlastního pole:

```csharp
class Rectangle
{
    public double Width { get; }                 // jen pro čtení
    public double Height { get; }
    public double Area => Width * Height;        // vypočtená, nemá pole

    public double Password { set { /* uložíme hash */ } }   // jen pro zápis (výjimečné)

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }
}
```

Přístup lze nastavit také odděleně pro `get` a `set`. Vlastnost je veřejná, ale hodnotu může měnit jen sama třída. Přístupový modifikátor u `get` nebo `set` musí být přísnější než modifikátor celé vlastnosti.

```csharp
class Counter
{
    public int Value { get; private set; }    // čtení všude, zápis jen uvnitř třídy

    public void Increase() => Value++;
}

var p = new Counter();
p.Increase();
Console.WriteLine(p.Value);   // 1
// p.Value = 5;               // chyba kompilace, set je private
```

### Metody

**Metoda** je pojmenovaný blok kódu, který může přijímat parametry a vracet hodnotu. Je to stejný pojem jako v jiných jazycích. Metoda `Deposit` v příkladu nic nevrací (`void`) a upraví stav objektu.

Stejnou metodu můžeme zapsat dvěma způsoby. Klasický zápis má tělo ve složených závorkách. Pokud tělo tvoří jediný výraz, můžeme použít zkrácený zápis s operátorem `=>` (**člen s výrazovým tělem**), který vypadá jako lambda výraz:

```csharp
class Calculator
{
    // klasický zápis
    public int Sum(int a, int b)
    {
        return a + b;
    }

    // stejná metoda zapsaná pomocí =>
    public int SumShort(int a, int b) => a + b;
}
```

Obě metody dělají totéž a volají se stejně. Zkrácený zápis se hodí pro jednoduché metody, delší logiku s více příkazy ponecháme v klasickém zápisu.

{% hint style="info" %}
U metod se velmi často používá k zápisu tzv. lambda výrazů. Poznáte je podle operátoru `=>`. Blíže bude tato oblast vysvětlena v [lambda-vyrazy](../../techniky/lambda-vyrazy/ "mention").
{% endhint %}

### Konstruktor

**Konstruktor** je speciální metoda, která se volá při vytvoření objektu operátorem `new` a připravuje jeho počáteční stav. Má stejný název jako třída a nemá návratový typ. Pokud žádný nenapíšeme, kompilátor vytvoří konstruktor bez parametrů. Pokud ale vlastní konstruktor s parametry napíšeme, bezparametrický už se automaticky nevytvoří.

```csharp
var account = new Account("Eva", 1000m);
account.Deposit(250m);
Console.WriteLine(account.Balance);   // 1250
```

{% hint style="info" %}
Konstruktory lze stejně jako klasické metody přetížit. Bude představeno v [polymorfismus.md](../../polymorfismus.md "mention").
{% endhint %}

### Funkce ToString()

Každý typ v C# dědí od typu `object` metodu **`ToString()`**, která vrací textovou podobu objektu. Výchozí implementace vrací pouze název typu, proto ji ve vlastních třídách **přepisujeme** pomocí klíčového slova `override`, jak ukazuje třída `Account` výše. `ToString()` se volá automaticky při výpisu objektu a při interpolaci řetězců. Přepisování metod si vysvětlíme podrobněji v kapitole o dědičnosti.

```csharp
Console.WriteLine(account);   // Eva: 1250 Kč
```

### Modifikátory přístupu

**Modifikátory přístupu** určují, odkud je člen nebo typ dostupný. Člen označený `public` je dostupný odkudkoliv, `private` pouze uvnitř vlastní třídy, `protected` uvnitř třídy a jejích potomků a `internal` v rámci stejného projektu (sestavení). Pokud modifikátor neuvedeme, mají členy tříd výchozí přístup `private` a typy `internal`. Doporučuje se zveřejňovat jen to, co je nezbytné.

Dostupnost jednotlivých modifikátorů shrnuje následující tabulka.

| Modifikátor | Ve stejné třídě | V jiné třídě stejného projektu | V potomkovi              | V libovolné jiné třídě |
| ----------- | --------------- | ------------------------------ | ------------------------ | ---------------------- |
| `public`    | ano             | ano                            | ano                      | ano                    |
| `internal`  | ano             | ano                            | ano, ve stejném projektu | ne                     |
| `protected` | ano             | ne                             | ano                      | ne                     |
| `private`   | ano             | ne                             | ne                       | ne                     |

Potomek je třída odvozená dědičností, které se věnuje kapitola [Dědičnost](../../dedicnost-1.md). Existují také kombinace `protected internal` (dostupné v rámci projektu a v potomcích) a `private protected` (dostupné v potomcích jen ve stejném projektu).

### Konstantní a readonly členy

Člen označený `const` je konstanta s hodnotou známou při překladu a je implicitně statický. Pole označené `readonly` lze přiřadit pouze při deklaraci nebo v konstruktoru, takže se po vytvoření objektu již nemění. Rozdíl je v tom, že hodnota `readonly` pole se může lišit objekt od objektu, zatímco konstanta je společná všem.

```csharp
class Circle
{
    public const double Pi = 3.14159;    // konstanta
    public readonly double Radius;      // nastavitelné jen v konstruktoru

    public Circle(double radius)
    {
        Radius = radius;
    }
}
```

Konstanta se uloží přímo do přeloženého kódu na každé místo, kde ji používáme. Proto její hodnotu musí znát kompilátor a může být jen z jednoduchých typů, například číslo, `bool` nebo `string`. Pole `readonly` se naplní až za běhu, takže hodnotu můžeme vypočítat, přečíst z konfigurace nebo vytvořit pomocí `new`. Zápis jen v konstruktoru nebo při deklaraci znamená, že po vytvoření objektu už pole nelze přepsat.

Kombinace **`static readonly`** se chová podobně jako `const` (hodnota je společná všem objektům a po inicializaci se nemění), ale hodnotu nemusí znát kompilátor. Hodí se tam, kde konstantu použít nelze, například pro objekt nebo hodnotu určenou za běhu. Inicializuje se jednou, při prvním použití třídy.

```csharp
class Settings
{
    public const int MaxAttempts = 3;                              // hodnota známá při překladu
    public static readonly DateTime StartedAt = DateTime.Now;     // hodnota určená za běhu
    public static readonly string[] Days = { "Po", "Út", "St" };  // objekt nelze dát do const
}

Console.WriteLine(Settings.MaxAttempts);   // 3
Console.WriteLine(Settings.StartedAt);    // čas prvního použití třídy
```

{% hint style="warning" %}
`readonly` chrání jen samotné pole před přepsáním. Pokud pole obsahuje objekt, například pole nebo seznam, jeho obsah lze dál měnit.
{% endhint %}

## Statické a instanční členy

**Instanční členy** patří konkrétnímu objektu a každý objekt má vlastní kopii. **Statické členy** (klíčové slovo `static`) patří samotnému typu a existují jediné pro celý program. Volají se přes název typu, nikoli přes proměnnou objektu.

```csharp
class Student
{
    public string Name = "";        // instanční člen: každý student má své jméno
    public static int Count;         // statický člen: jediný pro celý program
}

var a = new Student { Name = "Eva" };
var b = new Student { Name = "Petr" };
Student.Count = 2;                   // přístup přes název typu

Console.WriteLine(a.Name);          // Eva
Console.WriteLine(b.Name);          // Petr
Console.WriteLine(Student.Count);    // 2
```

Každý objekt má vlastní `Name`, ale `Count` existuje jen jednou a čte se přes název třídy `Student`, ne přes proměnnou `a` nebo `b`.

### Statické metody, vlastnosti a pole

Statický člen používáme pro data a operace, které nejsou vázané na jeden objekt, například pro počítadlo vytvořených instancí nebo pomocné funkce. Statická metoda nemá přístup k instančním členům, protože nemá žádný konkrétní objekt, nad kterým by pracovala. Všechny dosud používané metody typu `Console.WriteLine` nebo `Math.Max` jsou statické.

```csharp
class Counter
{
    public static int Created { get; private set; }

    public Counter()
    {
        Created++;
    }

    public static string Description() => $"Vytvořeno objektů: {Created}";
}

new Counter();
new Counter();
Console.WriteLine(Counter.Description());   // Vytvořeno objektů: 2
```

Každé volání konstruktoru zvýší sdílené statické počítadlo. Ke statickým členům přistupujeme zápisem `Counter.Created`.

### Statické třídy a statický konstruktor

**Statická třída** (`static class`) obsahuje pouze statické členy a nelze z ní vytvořit instanci ani od ní dědit. Hodí se pro sady pomocných funkcí, například `Math` nebo `Console`.

**Statický konstruktor** je konstruktor označený `static`, který nemá parametry ani modifikátor přístupu a běhové prostředí jej zavolá automaticky jedenkrát, před prvním použitím typu. Slouží k inicializaci statických dat.

```csharp
static class MathHelper
{
    public static readonly double[] Powers;

    static MathHelper() // statický konstruktor
    {
        Powers = new double[] { 1, 2, 4, 8 };
    }

    public static double Doubled(double x) => x * 2;
}
```

{% hint style="info" %}
Statický konstruktor lze použít i v nestatické třídě.
{% endhint %}

## Shrnutí

Datový typ určuje, jaká data proměnná uchovává a jaké operace s ní lze provádět. Typy se dělí na **hodnotové** (`int`, `double`, `bool`, `char`, `enum`, `struct`), které se při přiřazení kopírují, a **referenční** (třídy, pole, `string`), u kterých se kopíruje odkaz. Proměnné deklarujeme a inicializujeme, případně s klíčovým slovem `var`. Základní číselné typy `byte`, `short`, `int`, `long` a typy `float`, `double`, `decimal` se liší rozsahem a přesností, pro peníze používáme `decimal`. Dále existují typy `bool`, `char` a výčty `enum`. Implicitní konverze probíhají automaticky bez ztráty informace, zatímco explicitní konverze vyžaduje přetypování. Vlastní typ se skládá z členů: **polí**, **vlastností** s `get` a `set`, **metod**, **konstruktorů** a přepsané metody `ToString()`. Přístup k nim řídí modifikátory `public`, `private`, `protected` a `internal`, neměnnost zajišťují `const` a `readonly`. **Statické členy** patří typu a sdílí je všechny instance, k čemuž slouží i statické třídy a statické konstruktory. Další možnosti, jako `Convert`, `Parse` a `TryParse`, `checked` a `unchecked`, neměnné typy, bitové operátory, příznakové výčty nebo porovnávání hodnot a referencí, najdete v [rozšiřující části](datove-typy-v-c-rozsireni.md).
