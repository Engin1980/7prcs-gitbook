# Kolekce - rozšíření

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](./) a není nezbytným minimem. Ukážeme si moderní zápis kolekcí, rozdíl mezi `IEnumerable` a `IQueryable`, odložené vyhodnocení LINQ dotazů a další užitečné operace, například seskupování, spojování a ploché mapování. Ukázky používají `studenti` ze základní části a předpokládají `using System.Linq;`.

## Inicializace kolekcí a collection expressions

**Kolekční výrazy** (_collection expressions_) jsou jednotný zápis pomocí hranatých závorek, který funguje pro pole, seznamy i další kolekce. Operátor rozšíření `..` vloží do nové kolekce všechny prvky jiné kolekce.

```csharp
int[] a = [1, 2, 3];
List<int> b = [4, 5];
List<int> spojene = [..a, ..b, 6];     // 1, 2, 3, 4, 5, 6

Console.WriteLine(string.Join(",", spojene));
```

Pokud je typ znám z kontextu (levá strana), zápis je velmi stručný. Prázdnou kolekci zapíšeme jako `[]`.

## IEnumerable\<T> vs  IQueryable\<T>

**`IEnumerable<T>`** představuje posloupnost, která se zpracovává **v paměti** v programu. Metody LINQ přijímají lambda výrazy jako delegáty a provádějí je přímo.&#x20;

**`IQueryable<T>`** představuje dotaz, jehož zpracování se předává externímu zdroji, nejčastěji databázi. Lambda výrazy se v takovém případě nepřekládají na spustitelný kód, ale na stromy výrazů, ze kterých knihovna (například Entity Framework) sestaví dotaz SQL. Díky tomu databáze vrací jen potřebné řádky a nepřenáší celou tabulku.&#x20;

Zápis dotazů je u obou stejný, a proto je důležité vědět, o který typ jde.

### Deferred execution

LINQ dotazy se standardně **nevyhodnocují v okamžiku zápisu**, ale až když výsledek skutečně potřebujeme, tedy při procházení nebo volání metody jako `ToList`. Tomu se říká **odložené vyhodnocení** (_deferred execution_). Dotaz je jen předpis a vykoná se pokaždé znovu.

```csharp
var cisla = new List<int> { 1, 2, 3 };
var vetsi = cisla.Where(c => c > 1);     // zatím se nic nevyhodnotilo

cisla.Add(10);                           // změníme zdroj
Console.WriteLine(string.Join(",", vetsi));   // 2,3,10, dotaz se vyhodnotil až teď
```

Výsledek obsahuje i prvek přidaný po zápisu dotazu, protože dotaz se spustil teprve při výpisu. Pokud je dotaz náročný a výsledek potřebujeme opakovaně, je lepší jej uložit.

### Okamžité vyhodnocení LINQ dotazů

Metody **`ToList`**, **`ToArray`**, **`ToDictionary`** a agregační metody (`Count`, `Sum`…) dotaz vyhodnotí **ihned** a vrátí hotový výsledek. Takový výsledek se už při změně zdroje nemění.

```csharp
var snimek = cisla.Where(c => c > 1).ToList();   // vyhodnoceno hned
cisla.Add(20);
Console.WriteLine(snimek.Count);                 // beze změny
```

Okamžité vyhodnocení použijeme, když potřebujeme zafixovat stav, nebo abychom se vyhnuli opakovanému provádění náročného dotazu.

## Další zajímavé LINQ operace

### GroupBy a Join

Metoda **`GroupBy`** rozdělí prvky do skupin podle klíče. Každá skupina má vlastnost `Key` a lze ji procházet.

```csharp
var podleVeku = studenti.GroupBy(s => s.Vek);
foreach (var skupina in podleVeku)
{
    Console.WriteLine($"{skupina.Key}: {string.Join(", ", skupina.Select(s => s.Jmeno))}");
}
// 20: Eva, Anna
// 22: Jan
// 21: Petr
```

Metoda **`Join`** spojí dvě kolekce podle shodných klíčů, podobně jako SQL `JOIN`.

```csharp
var predmety = new[] { ("Eva", "Matematika"), ("Jan", "Fyzika") };

var spojeni = studenti.Join(
    predmety,
    s => s.Jmeno,                 // klíč z první kolekce
    p => p.Item1,                 // klíč z druhé kolekce
    (s, p) => $"{s.Jmeno}: {p.Item2}");

Console.WriteLine(string.Join("; ", spojeni));   // Eva: Matematika; Jan: Fyzika
```

### Any, All a Contains

Metody **`Any`** (existuje alespoň jeden), **`All`** (splňují všechny) a **`Contains`** (obsahuje prvek) vrací `bool` a hodí se pro kontroly bez ručního cyklu.

```csharp
Console.WriteLine(studenti.Any(s => s.Prumer < 1.2));    // True
Console.WriteLine(studenti.All(s => s.Vek >= 20));       // True
Console.WriteLine(studenti.Any());                       // True, kolekce není prázdná
```

Zápis `Any()` je pro kontrolu neprázdné kolekce lepší než `Count() > 0`, protože se ukončí po prvním nalezeném prvku.

### SelectMany

**`SelectMany`** projde každý prvek, získá z něj kolekci a výsledky „zploští“ do jedné posloupnosti. Použijeme ji u vnořených kolekcí.

```csharp
var tridy = new List<List<string>>
{
    new() { "Eva", "Jan" },
    new() { "Petr" }
};

var vsichni = tridy.SelectMany(t => t);
Console.WriteLine(string.Join(", ", vsichni));   // Eva, Jan, Petr
```

Kdybychom použili `Select`, dostali bychom seznam seznamů, zatímco `SelectMany` vrací jednu plochou posloupnost.

### Distinct a DistinctBy

**`Distinct`** odstraní duplicitní prvky. **`DistinctBy`** je odstraní podle zadaného klíče a ponechá první prvek s daným klíčem.

```csharp
var cisla2 = new[] { 1, 2, 2, 3, 3, 3 };
Console.WriteLine(string.Join(",", cisla2.Distinct()));       // 1,2,3

var jedenZKazdeho = studenti.DistinctBy(s => s.Vek);
Console.WriteLine(jedenZKazdeho.Count());                     // 3
```

### ThenBy a vícenásobné řazení

Prvním kritériem řazení je `OrderBy`, další kritéria přidává **`ThenBy`** (a `ThenByDescending`). Pokud bychom místo toho opět použili `OrderBy`, předchozí řazení by se přepsalo.

```csharp
var serazeni = studenti
    .OrderBy(s => s.Vek)
    .ThenByDescending(s => s.Prumer)
    .Select(s => s.Jmeno);

Console.WriteLine(string.Join(", ", serazeni));   // Eva, Anna, Petr, Jan
```

## Anonymní typy

**Anonymní typ** je typ bez názvu, který vytvoříme zápisem `new { ... }` a který kompilátor odvodí z uvedených vlastností. Používá se v dotazech, které vybírají jen některé vlastnosti, a odkazujeme se na něj pomocí `var`.

```csharp
var vyber = studenti.Select(s => new { s.Jmeno, Dospely = s.Vek >= 21 });
foreach (var v in vyber)
{
    Console.WriteLine($"{v.Jmeno}: {v.Dospely}");
}
```

Anonymní typy jsou neměnné a platí jen v rámci metody. Pro data předávaná dál je lepší `record`.

## Výkonnostní aspekty LINQ

LINQ je pohodlný, ale má režii: vytváří pomocné objekty a deleguje volání lambda výrazů. Pro většinu aplikací je rozdíl zanedbatelný a čitelnost má přednost. Je vhodné vědět o několika pastech:

* Dotaz s odloženým vyhodnocením se při každém procházení provede znovu, takže jej nad velkou kolekcí neprocházíme opakovaně. Pokud tedy například chceme zjistit počet organizací v databzi a pak druhým příkazem jejich názvy, může se jedna zbytečně o dva interni SQL dotazy do databáze, což bude pomalé.
* Metoda `Count()` bez podmínky projde u některých kolekcí všechny prvky (u seznamů je rychlá) a `Any()` je často lepší.&#x20;
* Kolekce `HashSet` nebo `Dictionary` jsou pro vyhledávání výrazně rychlejší než opakované prohledávání seznamu pomocí `First()` či `Where()`. Při podezření na pomalý kód nejprve měříme, teprve potom optimalizujeme.

## Shrnutí

**Kolekční výrazy** `[..]` sjednocují zápis kolekcí. Rozhraní `IEnumerable<T>` zpracovává data v paměti, `IQueryable<T>` je předává externímu zdroji, například databázi. LINQ dotazy se **vyhodnocují odloženě**, dokud nezavoláme `ToList`, `ToArray` nebo agregaci, které je vyhodnotí **okamžitě**. Dále jsme poznali `GroupBy`, `Join`, `Any`, `All`, `Contains`, `SelectMany`, `Distinct` a `DistinctBy`, vícenásobné řazení pomocí `ThenBy` a anonymní typy. U výkonu platí, že čitelnost obvykle převažuje, ale je nutné se vyhnout opakovanému vyhodnocování náročných dotazů.
