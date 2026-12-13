# Hodnotové datové typy

Rozdíl mezi hodnotovými a referenčními typy patří k nejdůležitějším myšlenkám jazyka C#. Určuje, jak se hodnoty ukládají v paměti, co se děje při přiřazení a při předávání do metod a proč se některé typy chovají jinak než jiné. V této kapitole se zaměříme na hodnotové typy. Vysvětlíme, jak se ukládají, a ukážeme, jak mohou hodnotové typy obsahovat i „prázdnou“ hodnotu pomocí `Nullable`. Hlavní částí je vlastní hodnotový typ, **struktura** (`struct`): jak se deklaruje a vytváří, jaké má členy a jak pracují její konstruktory.

## Hodnotové datové typy

**Hodnotový typ** (_value type_) uchovává přímo svá data. Patří mezi ně všechny číselné typy (`int`, `double`, `decimal`…), `bool`, `char`, výčty `enum` a struktury `struct`. Základní vlastnost je, že proměnná hodnotového typu **obsahuje hodnotu samotnou**, a nikoli odkaz na ni. Proto se při přiřazení nebo předání do metody hodnota kopíruje. Změna kopie původní proměnnou neovlivní.

```csharp
int a = 5;
int b = a;
b = 10;
Console.WriteLine($"{a}, {b}");   // 5, 10
```

Takový typ se také nikdy nemůže odkazovat sám na sebe a proměnná hodnotového typu nemůže mít hodnotu `null`, pokud ji k tomu výslovně nepřipravíme (viz dále).

Hodnotové typy se v jazyce C# dělí do několika skupin. Nejprve rozlišujeme typy, které nemohou být `null` (*non-nullable*), a jejich **nullable** varianty, které vzniknou připojením otazníku (`int?`). Mezi typy bez `null` patří **struktury** (`struct`) a **výčty** (`enum`). Struktury pak zahrnují **jednoduché typy** (*simple types*), kterými jsou číselné typy a `bool`, vlastní struktury deklarované klíčovým slovem `struct` a **n-tice** (*tuples*, například `(int, string)`). Číselné typy se dále dělí na celočíselné (`byte`, `int`, `long`, `char` a další), typy s plovoucí desetinnou čárkou (`float`, `double`) a `decimal`. Všimněte si, že i `int` nebo `bool` jsou ve skutečnosti struktury, jen vestavěné do jazyka. Členění ukazuje následující schéma a přesnější zápis v gramatice jazyka pod ním.

```mermaid
flowchart TB
    V["Hodnotové typy"] --> N["Bez null"]
    V --> NN["Nullable (např. int?)"]
    N --> S["Struktury"]
    N --> E["Výčty (enum)"]
    S --> J["Jednoduché typy"]
    S --> VS["Vlastní struct"]
    S --> T["N-tice"]
    J --> C["Číselné typy"]
    J --> B["bool"]
    C --> CI["Celočíselné + char"]
    C --> CF["float, double"]
    C --> D["decimal"]
```

```antlr
value_type
    : non_nullable_value_type
    | nullable_value_type
    ;

non_nullable_value_type
    : struct_type
    | enum_type
    ;

struct_type
    : type_name
    | simple_type
    | tuple_type
    ;

simple_type
    : numeric_type
    | 'bool'
    ;

numeric_type
    : integral_type
    | floating_point_type
    | 'decimal'
    ;

integral_type
    : 'sbyte'
    | 'byte'
    | 'short'
    | 'ushort'
    | 'int'
    | 'uint'
    | 'nint'
    | 'nuint'
    | 'long'
    | 'ulong'
    | 'char'
    ;

floating_point_type
    : 'float'
    | 'double'
    ;

tuple_type
    : '(' tuple_type_element (',' tuple_type_element)+ ')'
    ;
    
tuple_type_element
    : type identifier?
    ;
    
enum_type
    : type_name
    ;

nullable_value_type
    : non_nullable_value_type nullable_type_annotation
    ;
```

Členění je převzato ze [specifikace jazyka C#](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/types#83-value-types).

## Princip ukládání hodnotových typů

Za běhu programu se paměť dělí na dvě hlavní oblasti. **Zásobník** (_stack_) je rychlá paměť, do které se ukládají lokální proměnné a parametry metod. Zaniká automaticky s ukončením metody. **Halda** (_heap_) je paměť pro objekty vytvořené operátorem `new`, o jejíž uvolnění se stará Garbage Collector. Lokální proměnná hodnotového typu leží obvykle přímo na zásobníku, zatímco u referenčního typu leží na zásobníku jen odkaz a objekt samotný je na haldě.

```mermaid
flowchart LR
    subgraph Z["Zásobník"]
        A["int a = 5"]
        B["int b = 5"]
        C["Person o (odkaz)"]
    end
    subgraph H["Halda"]
        D["Objekt Person"]
    end
    C --> D
```

{% hint style="info" %}
Zjednodušení: hodnotový typ nemusí vždy ležet na zásobníku. Pokud je například polem uvnitř objektu referenčního typu, je uložen společně s tímto objektem na haldě. Podstatné je, že hodnotová proměnná obsahuje data přímo, ne odkaz.
{% endhint %}

## Nullable hodnotové typy

Hodnotová proměnná musí mít vždy hodnotu, proto `int x = null;` je chyba kompilace. V praxi ale často potřebujeme vyjádřit, že hodnota **chybí**, například neznámý věk nebo nevyplněné datum. K tomu slouží **nullable hodnotové typy**, které zapíšeme připojením otazníku: `int?`, `bool?`, `DateTime?`. Jde o zkratku za strukturu `Nullable<T>`, která obsahuje hodnotu a příznak, zda hodnota existuje.

```csharp
int? age = null;
Console.WriteLine(age.HasValue);   // False

age = 25;
Console.WriteLine(age.HasValue);   // True
Console.WriteLine(age.Value);      // 25

int value = age ?? 0;            // 25, při null by se použila 0, coalesce
bool? consent = null;              // tři stavy: true, false, null
```

Vlastnost `HasValue` říká, zda hodnota existuje, a `Value` ji vrací. Pokud `Value` čteme u prázdné hodnoty, dojde k výjimce `InvalidOperationException`. Bezpečnější je operátor `??`, který při chybějící hodnotě použije zadanou výchozí.&#x20;

{% hint style="info" %}
Při práci s null hodnotami se v C# často používají speciální techniky. Budou představeny v [#null-handling](../../techniky/specificke-konstrukce-c/#null-handling "mention").
{% endhint %}

## Struktury

**Struktura** je uživatelsky definovaný hodnotový typ, který se deklaruje klíčovým slovem `struct`. Používá se pro malé, jednoduché datové celky, které logicky představují jednu hodnotu, například bod, barvu nebo rozměr. Jazyk má řadu vestavěných struktur, například `DateTime`, `TimeSpan` nebo `Guid`. Na rozdíl od třídy je struktura kopírována při každém přiřazení.

```csharp
struct Point
{
    public int X;
    public int Y;
}

Point a = new Point { X = 1, Y = 2 };
Point b = a;          // kopie celé struktury
b.X = 100;

Console.WriteLine(a.X);   // 1
Console.WriteLine(b.X);   // 100
```

Struktura `Point` má dvě pole. Přiřazením `Point b = a` vznikla nezávislá kopie, takže změna `b.X` se v `a` neprojeví. Kdyby `Point` byla třída, ukazovaly by `a` i `b` na týž objekt a obě proměnné by obsahovaly hodnotu 100. Instanci struktury lze vytvořit i bez `new`, ale pak musíme před použitím nastavit všechna její pole.

{% hint style="info" %}
Z pohledu programátora se syntakticky se strukturou pracuje stejně jako s třídou (vytváření proměnných, klíčové slovo `new`, práce s instancemi). Pokud potřebujete nejdříve osvěžit povědomí o třídách, viz [#trida-objekt-a-instance](../referencni-datove-typy/#trida-objekt-a-instance "mention")
{% endhint %}

### Členové struktur

Struktura může obsahovat stejné druhy členů jako třída: pole, vlastnosti, metody, konstruktory, operátory a konstanty. **Nemůže** však dědit od jiné struktury nebo třídy (implementovat rozhraní ale smí) a ostatní typy od ní nemohou dědit. Dále nelze u polí uvést inicializátor, pokud nemá struktura konstruktor (v novějších verzích jazyka již toto omezení neplatí).

```csharp
struct Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public double Distance() => Math.Sqrt(X * X + Y * Y);

    public override string ToString() => $"[{X}; {Y}]";
}
```

Metoda `Distance` spočítá vzdálenost bodu od počátku a `ToString` vrací čitelný zápis. Takovou strukturu používáme stejně jako třídu.

### Konstruktor struktur

Struktura má vždy k dispozici **implicitní konstruktor bez parametrů**, který nastaví všechny členy na výchozí hodnoty (číslo na 0, `bool` na `false`, odkaz na `null`). Vlastní konstruktory s parametry můžeme přidat, ale v každém z nich musí být všechna pole inicializována.

```csharp
struct Point
{
    public int X { get; }
    public int Y { get; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}

var p = new Point(3, 4);
var q = new Point();      // výchozí konstruktor, X = 0, Y = 0
Console.WriteLine($"{p.X}, {p.Y}");   // 3, 4
```

V příkladu jsou vlastnosti pouze pro čtení a nastavují se v konstruktoru, takže jde o **neměnnou** strukturu. Takové struktury jsou doporučená praxe, protože se u nich neztrácejí změny provedené na kopiích.

{% hint style="info" %}
Kdy zvolit `struct` a kdy `class`? Struktura se hodí pro malé (zhruba do 16 bajtů), neměnné datové celky, které představují jedinou hodnotu. Pro objekty s identitou, vnitřním stavem a chováním použijeme třídu. Rozdíl mezi nimi shrnuje také kapitola o záznamech.
{% endhint %}

## Shrnutí

**Hodnotové typy** (`int`, `double`, `bool`, `char`, `enum`, `struct`) uchovávají vlastní hodnotu a při přiřazení se kopírují. Lokální hodnoty leží obvykle na **zásobníku**, objekty referenčních typů na **haldě**. Pokud potřebujeme u hodnotového typu vyjádřit chybějící hodnotu, použijeme **nullable typy** (`int?`) s vlastnostmi `HasValue` a `Value` a operátorem `??`. **Struktura** (`struct`) je vlastní hodnotový typ, který deklarujeme klíčovým slovem `struct`. Může obsahovat pole, vlastnosti, metody i konstruktory, ale nepodporuje dědičnost. Vždy má výchozí konstruktor a vlastní konstruktor musí inicializovat všechna pole. Dalšími tématy, jako jsou `readonly struct`, `ref struct`, rovnost hodnot, kopírování a **boxing**, se zabývá [rozšiřující část](hodnotove-datove-typy-rozsireni.md).
