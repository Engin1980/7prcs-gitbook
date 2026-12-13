# Hodnotové datové typy - rozšíření

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](./) a není nezbytným minimem. Ukážeme si neměnné struktury (`readonly struct`), speciální `ref struct`, rovnost hodnot, kopírování hodnotových typů a jev zvaný boxing.

## readonly struct

Struktura označená **`readonly struct`** je neměnná na úrovni jazyka: kompilátor zajistí, že všechna její pole a vlastnosti jsou jen pro čtení, a ohlásí chybu, pokud se je pokusíme změnit. Takový typ je bezpečnější, protože nemůže dojít k nechtěné změně kopie, a kompilátor může při jeho předávání vynechat některé zbytečné kopie, což zlepšuje výkon.

```csharp
readonly struct Point
{
    public int X { get; }
    public int Y { get; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public Point Shift(int dx, int dy) => new Point(X + dx, Y + dy);
}
```

Metoda `Shift` původní bod nemění, ale vrací nový. Pro malé datové celky je tento zápis doporučený.

## ref struct

**`ref struct`** je struktura, která může existovat pouze na zásobníku a nikdy se nepřesune na haldu. Z toho plynou omezení: nelze ji použít jako pole třídy, nelze ji umístit do kolekce a nesmí být použita v `async` metodách. Využívá se tam, kde záleží na výkonu a práci s pamětí bez zatěžování Garbage Collectoru. Nejznámějšími příklady jsou typy `Span<T>` a `ReadOnlySpan<T>`, které umožňují pracovat s úsekem paměti bez kopírování.

```csharp
int[] numbers = { 1, 2, 3, 4, 5 };
Span<int> slice = numbers.AsSpan(1, 3);   // pohled na prvky 2, 3, 4
slice[0] = 20;
Console.WriteLine(numbers[1]);            // 20, Span nekopíruje data
```

`Span` je pohled na původní pole, takže změna prvku je vidět v původním poli. Vlastní `ref struct` budete psát vzácně, ale je dobré vědět, že tato možnost existuje.

## Value equality u struktur a záznamů

Struktury mají standardně definovanou **rovnost hodnot**: metoda `Equals` porovná všechna pole. Výchozí implementace používá reflexi a je poměrně pomalá, proto se u struktur, které se často porovnávají, doporučuje implementovat rovnost vlastní. Jednodušší cestou je použít `record struct` (viz kapitola o záznamech [record.md](../record.md "mention")), který rovnost včetně `GetHashCode` vygeneruje automaticky.

```csharp
var a = new Point(1, 2);
var b = new Point(1, 2);
Console.WriteLine(a.Equals(b));   // True, stejné hodnoty
// Console.WriteLine(a == b);     // chyba kompilace, operátor == není definován
```

Operátor `==` pro vlastní strukturu automaticky k dispozici není, musíme jej definovat sami, nebo použít `record struct`.

{% hint style="info" %}
**Reflexe** (*reflection*) je mechanismus, který umožňuje programu za běhu zjišťovat informace o typech, například jejich členy, a pracovat s nimi, aniž by je znal při překladu. Je flexibilní, ale pomalejší než běžný kód. Více najdete v [dokumentaci k reflexi](https://learn.microsoft.com/cs-cz/dotnet/csharp/advanced-topics/reflection-and-attributes/).
{% endhint %}

## Kopírování hodnotových typů

Při přiřazení se struktura zkopíruje **celá**. Obsahuje-li však pole referenčního typu, zkopíruje se jen **odkaz**, takže původní i kopie sdílejí tentýž vnitřní objekt. Jde o tzv. mělkou kopii (_shallow copy_).

```csharp
struct NumberList
{
    public int[] Numbers;
}

var a = new NumberList { Numbers = new[] { 1, 2, 3 } };
var b = a;
b.Numbers[0] = 99;
Console.WriteLine(a.Numbers[0]);   // 99, pole sdílejí obě struktury
```

Struktura se zkopírovala, ale pole uvnitř je referenční typ, a proto zůstalo jedno společné. Tento jev je častým zdrojem chyb a další důvod, proč mají mít struktury jednoduchý obsah.

## Boxing hodnotových typů

Jazyk C# je plně objektově orientovaný, a proto je v něm všechno **objekt**. Všechny typy, hodnotové i referenční, jsou přímo či nepřímo odvozeny od typu `object` (`System.Object`), a do proměnné typu `object` lze tak přiřadit libovolnou hodnotu: číslo, text i instanci vlastní třídy. Právě to je důvod, proč existuje boxing. Hodnotový typ, který leží na zásobníku, se musí „zabalit“, aby se do proměnné typu `object` vešel jako objekt na haldě.

**Boxing** je převod hodnotového typu na referenční typ `object` (nebo na rozhraní). Hodnota se vloží do nově vytvořeného objektu na haldě. Opačný proces, **unboxing**, hodnotu z objektu opět vyjme a vyžaduje explicitní přetypování. Boxing zatěžuje paměť a Garbage Collector, a proto se mu v kódu, který je kritický na výkon, snažíme vyhnout.

```csharp
int number = 42;
object boxed = number;        // boxing, vznikne nový objekt na haldě
int back = (int)boxed;       // unboxing

number = 100;
Console.WriteLine(boxed);    // 42, obal je nezávislá kopie
// long chyba = (long)boxed; // InvalidCastException, unboxing vyžaduje původní typ
```

Hodnota v krabici je kopie, takže pozdější změna původní proměnné ji neovlivní. Při unboxingu musíme použít přesně ten typ, který byl zabalen. Používání generických kolekcí, například `List<int>`, boxingu zabraňuje, čemuž se věnuje kapitola o kolekcích.

## Shrnutí

**`readonly struct`** zaručuje neměnnost struktury a pomáhá výkonu. **`ref struct`** žije jen na zásobníku, což umožňuje efektivní práci s pamětí, například pomocí `Span<T>`, ale přináší omezení použití. Struktury mají rovnost hodnot, vlastní operátor `==` ale musíme doplnit sami, nebo použít `record struct`. Při **kopírování** se struktura zkopíruje celá, ale referenční pole uvnitř jen mělce. **Boxing** zabalí hodnotový typ do objektu na haldě a **unboxing** jej vrací zpět.
