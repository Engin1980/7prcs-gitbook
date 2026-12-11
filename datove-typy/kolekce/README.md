# Kolekce

Programy téměř vždy pracují s více hodnotami najednou: seznamem studentů, položkami objednávky nebo naměřenými teplotami. K jejich uložení slouží **kolekce**, tedy datové struktury, které uchovávají skupinu prvků a nabízejí operace pro jejich přidávání, vyhledávání a procházení. V kapitole si představíme pole a nejdůležitější kolekce knihovny .NET: seznam `List<T>`, množinu `HashSet<T>`, frontu `Queue<T>`, zásobník `Stack<T>` a slovník `Dictionary<TKey, TValue>`. Řekneme si, jak se vybírá vhodná kolekce, jak se s nimi pracuje a jaké společné rozhraní využívají. Na závěr se seznámíme s **LINQ**, tedy dotazovacím jazykem integrovaným do C#, který umožňuje prvky kolekcí stručně filtrovat, třídit a sumarizovat.

## Kolekce v C\#

**Kolekce** je objekt, který obsahuje více prvků a umožňuje s nimi pracovat jako s celkem. Různé kolekce se liší tím, jak prvky organizují, a tím i tím, které operace jsou rychlé. Seznam umožňuje přístup podle pořadí, množina zaručuje jedinečnost prvků, slovník vyhledává podle klíče. Správný výběr kolekce často rozhoduje o čitelnosti a rychlosti programu. Kolekce ve jmenném prostoru `System.Collections.Generic` jsou **generické**, takže při jejich vytvoření určíme typ prvků a kompilátor jej hlídá.

## Pole (Array)

**Pole** je kolekce prvků **stejného typu** s pevným počtem, uložených za sebou v paměti. Přístup k prvku podle indexu (od nuly) je velmi rychlý, ale velikost pole nelze po vytvoření změnit. Pole je referenční typ, i když obsahuje hodnotové prvky.

```csharp
int[] teploty = new int[5];                  // pět nul
int[] cisla = { 3, 1, 4, 1, 5 };             // inicializace hodnotami

cisla[0] = 10;
Console.WriteLine(cisla.Length);             // 5
Console.WriteLine(cisla[^1]);                // 5, poslední prvek

Array.Sort(cisla);
Console.WriteLine(string.Join(",", cisla));  // 1,1,4,5,10
// cisla[5] = 0;   // IndexOutOfRangeException
```

Pokus o přístup mimo rozsah vyvolá výjimku `IndexOutOfRangeException`. Pro řazení, hledání nebo obracení pole slouží statické metody třídy `Array`.

### Jednorozměrná a vícerozměrná pole

Vedle jednorozměrného pole existují **obdélníková** vícerozměrná pole (`int[,]`) a **zubatá** pole (`int[][]`), tedy pole polí s řádky různé délky.

```csharp
int[,] matice = new int[2, 3]
{
    { 1, 2, 3 },
    { 4, 5, 6 }
};
Console.WriteLine(matice[1, 2]);       // 6
Console.WriteLine(matice.GetLength(0)); // 2 řádky

int[][] zubate = new int[2][];
zubate[0] = new[] { 1, 2 };
zubate[1] = new[] { 3, 4, 5 };
Console.WriteLine(zubate[1].Length);   // 3
```

Obdélníkové pole má pevný tvar, zubaté umožňuje různě dlouhé řádky.

## Dynamická kolekce List\<T>

{% hint style="info" %}
Kolekce se v C# používají dnes výhradně genericky, tedy s neurčeným typem `<T>`. Programátor pak za běhu určí, co bude konkrétní typ, který se do kolekce bude ukládat a kompilátor tímto typem nahradí všechny odkazy na `T`.\
Představte si tedy pod `T` vždy nějaký konkrétní typ, například `String`, či `int`.

Více viz [#genericke-a-negenericke-kolekce](./#genericke-a-negenericke-kolekce "mention").
{% endhint %}

**`List<T>`** je seznam s proměnnou velikostí, který se nejčastěji používá místo pole. Vnitřně využívá pole a při potřebě je automaticky zvětšuje. Přístup podle indexu je rychlý, vkládání na konec také, vkládání doprostřed nebo mazání uprostřed vyžaduje přesun dalších prvků.

```csharp
var jmena = new List<string> { "Eva", "Jan" };

jmena.Add("Petr");                       // přidání na konec
jmena.Insert(0, "Anna");                 // vložení na pozici
jmena.Remove("Jan");                     // odebrání prvku
Console.WriteLine(jmena.Count);          // 3
Console.WriteLine(jmena[0]);             // Anna
Console.WriteLine(jmena.Contains("Eva")); // True
```

Počet prvků vrací vlastnost `Count` (u pole je to `Length`). Dále existují metody `RemoveAt`, `IndexOf`, `Sort`, `Reverse` a `Clear`.

## Kolekce HashSet\<T>

**`HashSet<T>`** je **množina**, tedy kolekce bez duplicit a bez určeného pořadí. Přidání, odebrání a zjištění, zda prvek existuje, jsou velmi rychlé. Hodí se k odstranění duplicit nebo k ověřování příslušnosti.

```csharp
var mesta = new HashSet<string> { "Ostrava", "Brno", "Ostrava" };
Console.WriteLine(mesta.Count);              // 2, duplicita se ignoruje
Console.WriteLine(mesta.Add("Brno"));        // False, už tam je
Console.WriteLine(mesta.Contains("Praha"));  // False

var jina = new HashSet<string> { "Brno", "Praha" };
mesta.IntersectWith(jina);                   // průnik
Console.WriteLine(string.Join(",", mesta));  // Brno
```

Množina nabízí i množinové operace: `UnionWith` (sjednocení), `IntersectWith` (průnik) a `ExceptWith` (rozdíl). Aby fungovala u vlastních typů, musí tyto typy správně implementovat rovnost.

## Kolekce Queue\<T> a Stack\<T>

**`Queue<T>`** je **fronta** (_FIFO_, _first in, first out_), kde se prvek přidává na konec a odebírá ze začátku, stejně jako při čekání na pokladně. **`Stack<T>`** je **zásobník** (_LIFO_, _last in, first out_), kde se prvek přidává i odebírá na jednom konci, jako při skládání talířů.

```csharp
var fronta = new Queue<string>();
fronta.Enqueue("první");
fronta.Enqueue("druhý");
Console.WriteLine(fronta.Dequeue());   // první
Console.WriteLine(fronta.Peek());      // druhý, jen nahlédnutí

var zasobnik = new Stack<string>();
zasobnik.Push("a");
zasobnik.Push("b");
Console.WriteLine(zasobnik.Pop());     // b
Console.WriteLine(zasobnik.Peek());    // a
```

Metoda `Peek` vrátí prvek bez odebrání. Odebrání z prázdné kolekce vyvolá výjimku `InvalidOperationException`; bezpečné jsou metody `TryDequeue` a `TryPop`. Zásobník využívá například funkce „zpět“ v editorech, fronta zpracování úloh v pořadí příchodu.

## Kolekce Dictionary\<TKey, TValue>

**`Dictionary<TKey, TValue>`** je **slovník**, který ukládá dvojice klíč–hodnota a umožňuje velmi rychle najít hodnotu podle klíče. Klíče musí být jedinečné.

{% hint style="info" %}
Slovníky obsahují dva generické parametry - prvním generickým parametrem je typ klíče, druhým je typ hodnoty. Typ `Dictionary<String, int>` tedy obsahuje jako klíče řetězce, kde ke každému řetězci je přiřazeno celé číslo. Typ `Dictionary<int, List<String>>` obsahuje jako klíče celá čísla; každému klíči je pak přiřazen list řetězců.
{% endhint %}

```csharp
var vek = new Dictionary<string, int>
{
    ["Eva"] = 30,
    ["Jan"] = 25
};

vek["Petr"] = 41;                       // přidání nebo přepsání
Console.WriteLine(vek["Eva"]);          // 30

if (vek.TryGetValue("Anna", out int hodnota))
    Console.WriteLine(hodnota);
else
    Console.WriteLine("Anna není ve slovníku.");

foreach (KeyValuePair<string, int> dvojice in vek)
{
    Console.WriteLine($"{dvojice.Key}: {dvojice.Value}");
}
```

Čtení hodnoty podle neexistujícího klíče vyvolá `KeyNotFoundException`, proto je bezpečnější `TryGetValue`. Slovník nezaručuje pořadí prvků s ohledem na jejich vložení. Pro kontrolu existence klíče slouží `ContainsKey`.

```mermaid
flowchart TB
    A{"Co potřebuji?"} -->|"seznam s pořadím a indexem"| L["List"]
    A -->|"jedinečné prvky"| H["HashSet"]
    A -->|"hodnota podle klíče"| D["Dictionary"]
    A -->|"první dovnitř, první ven"| Q["Queue"]
    A -->|"poslední dovnitř, první ven"| S["Stack"]
    A -->|"pevný počet prvků"| P["Pole"]
```

## Generické a negenerické kolekce

Ve jmenném prostoru `System.Collections` existují starší **negenerické** kolekce (například `ArrayList`), které uchovávají prvky typu `object`. U hodnotových typů přitom vzniká boxing a při čtení se musí přetypovávat, takže hrozí chyby za běhu. **Generické** kolekce, jako `List<T>`, jsou typově bezpečné, rychlejší a čitelnější. V nových programech používáme výhradně generické kolekce.

```csharp
// negenerická: ArrayList a = new ArrayList { 1, "text" };  // zbytečné riziko
var seznam = new List<int> { 1, 2, 3 };    // typově bezpečné
// seznam.Add("text");                      // chyba kompilace
```

{% hint style="danger" %}
Negenerické kolekce zmiňujeme pro úplnost. Generické kolekce se používají od .NET 2.0 od roku 2005 a proto negenerické kolekce dnes již nepoužívejte.
{% endhint %}

## Základní operace s kolekcemi

### Přidávání, odebírání a vyhledávání prvků

Operace se v různých kolekcích jmenují obdobně: `Add`, `Remove`, `Contains`, `Clear` a vlastnost `Count`. U `List<T>` navíc používáme `Find`, `FindAll`, `Exists` a `IndexOf`, které přijímají podmínku zapsanou **lambdou**:

```csharp
var cisla = new List<int> { 5, 12, 8, 20, 3 };
int prvniVetsi = cisla.Find(c => c > 10);            // 12
List<int> vetsi = cisla.FindAll(c => c > 7);         // 12, 8, 20
cisla.RemoveAll(c => c < 6);                         // odstraní 5 a 3
Console.WriteLine(string.Join(",", cisla));          // 12,8,20
```

Lambda výraz `c => c > 10` je krátká funkce, která pro prvek `c` vrací, zda splňuje podmínku. Podrobněji se jí věnuje kapitola o delegátech.

### Procházení kolekcí pomocí foreach

Cyklus `foreach` projde všechny prvky kolekce bez použití indexu. Funguje pro každou kolekci, která implementuje `IEnumerable`.&#x20;

{% hint style="warning" %}
Během procházení **nelze** kolekci měnit (přidávat ani odebírat prvky), jinak se vyvolá `InvalidOperationException`.
{% endhint %}

```csharp
foreach (int c in cisla)
{
    Console.WriteLine(c);
}
// foreach (int c in cisla) cisla.Remove(c);   // InvalidOperationException
```

Pokud potřebujeme prvky při procházení odebírat, použijeme `RemoveAll` nebo projdeme kopii kolekce.

### Rozhraní IEnumerable\<T> a ICollection\<T>

Typy patřící mezi kolekce se vyznačují podobným chováním a podobně nazvanými metodami. Je to proto, že staví na rozhraních, které postupně upřesňují jejich chování.

todoai: udělej tu mermaid schéma ukazující vztahy mezi třídamy a rozhraními relevantními vúči kolekcím - tzn. vlastně class diagram s ukázáním dědičnosti a implementace od nadřazených typů. začleň všechny relevantní typy.

Společné chování kolekcí je popsáno rozhraními. **`IEnumerable<T>`** je nejobecnější: znamená „lze projít prvek po prvku“, a umožňuje proto použít `foreach` a LINQ. **`ICollection<T>`** přidává `Count`, `Add`, `Remove` a `Contains`. Dále existují `IList<T>` s přístupem podle indexu a `IDictionary<TKey, TValue>`. Metody, které kolekci jen čtou, je dobré deklarovat s parametrem `IEnumerable<T>`, protože přijmou pole, seznam i množinu.

```csharp
static int Soucet(IEnumerable<int> cisla)
{
    int s = 0;
    foreach (int c in cisla) s += c;
    return s;
}

Console.WriteLine(Soucet(new int[] { 1, 2, 3 }));          // 6
Console.WriteLine(Soucet(new List<int> { 4, 5 }));         // 9
```

Jde o využití polymorfismu přes rozhraní, který jsme si představili v dřívějších kapitolách.

## Úvod do LINQ

**LINQ** (_Language Integrated Query_) je sada metod a syntaxe pro dotazování nad kolekcemi. Místo ručních cyklů popíšeme, **co** chceme získat, a ne **jak** to provést. LINQ je dostupný přes `using System.Linq;` (v moderních projektech se připojuje automaticky) a funguje nad libovolnou kolekcí implementující `IEnumerable<T>`. Ukázky pracují s následujícími daty.

```csharp
var studenti = new List<Student>
{
    new("Eva", 20, 1.3),
    new("Jan", 22, 2.0),
    new("Petr", 21, 1.8),
    new("Anna", 20, 1.1)
};

record Student(string Jmeno, int Vek, double Prumer);
```

{% hint style="info" %}
Dejte si pozor, ať máte opravdu importovaný jmenný prostor `System.Linq` (nebo jiný poskytující LINQ metody). V opačném případě vám níže uvedené metody nebudou fungovat.

Zmiňujeme to, protože některé nástroje pro čištění kódu vám mohou nepoužívané příkazy `using` odstranit a s nimi i odkaz na tento jmenný prostor.
{% endhint %}

{% hint style="info" %}
Tvrzení, že LINQ metody jsou spojené s jmenným prostorem `System.Linq` není úplně přesné. Některé další mechanismy (například dotazování se do databáze) mohou také tyto metody využívat a požadovaný jmenný prostor je jiný.

Celá implementace je totiž založena na tzv. rozšiřujících metodách, které jsou popsány v [#extension-methods](../../techniky/specificke-konstrukce-c/#extension-methods "mention").

Nám pro zjednodušení ale bude zatím stačit výše uvedený jmenný prostor, který umožňuje používat LINQ přístupy nad kolekcemi v paměti.
{% endhint %}

### Syntaxe LINQ

{% hint style="info" %}
Problematika LINQ intenzivně využívá tzv. lambda výrazů. Proto doporučujeme se nejdříve seznámit s kapitolou popisující lambda výrazy [lambda-vyrazy](../../techniky/lambda-vyrazy/ "mention").
{% endhint %}

Dotaz lze zapsat dvěma způsoby, které dávají stejný výsledek. **Method syntax** používá řetězení metod a lambda výrazů, **query syntax** připomíná dotazovací jazyk SQL.

```csharp
// method syntax
var a = studenti.Where(s => s.Prumer < 1.5).Select(s => s.Jmeno);

// query syntax
var b = from s in studenti
        where s.Prumer < 1.5
        select s.Jmeno;

Console.WriteLine(string.Join(", ", a));   // Eva, Anna
```

V praxi je častější method syntax a budeme ji používat i my. Výsledek dotazu je `IEnumerable<T>`, který lze procházet pomocí `foreach` nebo převést na seznam metodou `ToList()`.

### Základní operace LINQ

Nejčastější operace jsou `Where` (filtrování), `Select` (transformace prvků) a `OrderBy` (řazení). Řazení sestupně zajišťuje `OrderByDescending`.

```csharp
var nejlepsi = studenti
    .Where(s => s.Vek == 20)
    .OrderBy(s => s.Prumer)
    .Select(s => s.Jmeno)
    .ToList();

Console.WriteLine(string.Join(", ", nejlepsi));   // Anna, Eva
```

Dotaz vybere dvacetileté studenty, seřadí je podle průměru vzestupně a vrátí jejich jména. Každá metoda pracuje s výsledkem té předchozí, a proto ji lze řetězit.

#### Where

todoai vysvěli lépe co je where a jak se používá; jaká lambda do něj vstupuje (predikát) a co se vrací

#### OrderBy

todoai: vysvětli lépe, jak se používá řazení (ale nevysvětluj ThenBy), jaká lambda do něj vstupuje (selector) a co se vrací

#### Select

todoai: vysvětli lépe, jak se používá výběr z objektu; jaká lambda do něj vstupuje (selector) a co se vrací. zmiň, že se dá vrátit i nový anonymní typ z vybraných vlastností který je pak typově bezpečný a ukaž, jak se to dělá.

### Agregační operace

**Agregační** metody shrnují kolekci do jedné hodnoty: `Count`, `Sum`, `Min`, `Max` a `Average`.

```csharp
Console.WriteLine(studenti.Count());                        // 4
Console.WriteLine(studenti.Count(s => s.Vek > 20));         // 2
Console.WriteLine(studenti.Average(s => s.Prumer));         // 1,55 (zaokrouhleno)
Console.WriteLine(studenti.Max(s => s.Vek));                // 22
Console.WriteLine(studenti.Sum(s => s.Vek));                // 83
```

Metody přijímají výraz, který určuje, kterou hodnotu agregovat. `Min`, `Max`, `Average` a `Sum` vyvolají u prázdné kolekce výjimku nebo vrátí nulu, což je třeba mít na paměti.

### Výběr prvků

Metody `First`, `FirstOrDefault`, `Single` a `SingleOrDefault` vybírají jeden prvek. Rozdíl je v tom, jak reagují, pokud odpovídající prvek chybí, případně je jich víc.

todoai: do následující tabulky přidej Last a LastOrDefault.

| Metoda            | Žádný prvek              | Jeden prvek | Více prvků |
| ----------------- | ------------------------ | ----------- | ---------- |
| `First`           | výjimka                  | prvek       | první      |
| `FirstOrDefault`  | výchozí hodnota (`null`) | prvek       | první      |
| `Single`          | výjimka                  | prvek       | výjimka    |
| `SingleOrDefault` | výchozí hodnota          | prvek       | výjimka    |

```csharp
var jan = studenti.FirstOrDefault(s => s.Jmeno == "Jan");
Console.WriteLine(jan?.Vek);                              // 22

var nikdo = studenti.FirstOrDefault(s => s.Jmeno == "Karel");
Console.WriteLine(nikdo == null);                         // True
```

Pokud je žádoucí, aby prvek existoval a byl jediný, zvolíme `Single`. Pokud nemusí existovat, použijeme varianty `OrDefault` a výsledek kontrolujeme.

### Práce s kolekcemi pomocí LINQ

LINQ lze s výhodou kombinovat. Dotaz může převést kolekci na slovník, seznam nebo pole (`ToDictionary`, `ToList`, `ToArray`), sečíst jen některé prvky nebo zjistit, zda je podmínka splněna.

```csharp
var podleJmena = studenti.ToDictionary(s => s.Jmeno, s => s.Prumer);
Console.WriteLine(podleJmena["Eva"]);    // 1,3

var jmenaVelkymi = studenti.Select(s => s.Jmeno.ToUpper()).ToArray();
Console.WriteLine(string.Join(" ", jmenaVelkymi));   // EVA JAN PETR ANNA
```

Díky LINQ se z ručního kódu s cykly a podmínkami stává krátký, deklarativní zápis, který je navíc snadné číst.

## Shrnutí

**Kolekce** uchovávají více prvků a různé typy se liší organizací a rychlostí operací. **Pole** má pevnou velikost a může být vícerozměrné nebo zubaté. **`List<T>`** je dynamický seznam, **`HashSet<T>`** množina bez duplicit, **`Queue<T>`** fronta (FIFO), **`Stack<T>`** zásobník (LIFO) a **`Dictionary<TKey, TValue>`** slovník pro vyhledávání podle klíče. V nových programech používáme **generické** kolekce, protože jsou typově bezpečné. Základní operace jsou `Add`, `Remove`, `Contains`, `Count` a procházení pomocí `foreach`, přičemž při procházení kolekci neměníme. Společné chování popisují rozhraní `IEnumerable<T>` a `ICollection<T>`. **LINQ** nabízí deklarativní dotazování v **method** nebo **query syntax**: `Where`, `Select` a `OrderBy`, agregace `Count`, `Sum`, `Min`, `Max`, `Average` a výběr prvku pomocí `First`, `FirstOrDefault`, `Single` a `SingleOrDefault`. Další možnosti, jako kolekční výrazy, odložené vyhodnocení, `GroupBy`, `Join`, `SelectMany` nebo `Distinct`, najdete v [rozšiřující části](kolekce-rozsireni.md).
