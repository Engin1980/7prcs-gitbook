# Record

Často potřebujeme typ, který pouze nese data: souřadnice, adresu, výsledek výpočtu nebo zprávu předávanou mezi částmi programu. Se třídou bychom museli ručně psát konstruktor, vlastnosti, metodu `ToString` a také porovnávání podle obsahu. Právě to nám ušetří **záznamy** (`record`), které kompilátor vybaví všemi těmito členy automaticky. V této kapitole si ukážeme, jak se záznam deklaruje a vytváří, jak se liší od struktury a třídy, co jsou `record struct` a `record class`, jak vypadají poziční záznamy a jak vytvořit upravenou kopii pomocí výrazu `with`.

## Záznamy

**Záznam** (_record_) je typ určený především k uchování dat s důrazem na neměnnost a **rovnost podle hodnot**. Kompilátor mu automaticky vygeneruje implementaci metod `Equals`, `GetHashCode`, `ToString`, operátory `==` a `!=` a podporu pro kopírování pomocí `with`. Díky tomu dva záznamy se stejným obsahem jsou rovny, ačkoli jde o různé objekty. To je rozdíl proti třídě, kde se standardně porovnávají reference.

Záznam deklarujeme klíčovým slovem `record`. Vlastnosti obvykle zapisujeme jako `init`, aby je šlo nastavit jen při vytváření.

```csharp
public record Person
{
    public string Name { get; init; } = "";
    public int Age { get; init; }
}

var a = new Person { Name = "Eva", Age = 30 };
var b = new Person { Name = "Eva", Age = 30 };

Console.WriteLine(a == b);                 // True, rovnost podle hodnot
Console.WriteLine(ReferenceEquals(a, b));  // False, jde o dva objekty
Console.WriteLine(a);                      // Person { Name = Eva, Age = 30 }
```

Operátor `==` srovnává obsah záznamů, a ne reference. Metoda `ToString` je již hotová a vypíše všechny vlastnosti, což se výborně hodí při ladění.

### Positional records

Nejstručnější zápis nabízí **poziční záznam** (_positional record_), ve kterém se vlastnosti uvedou přímo v závorce za názvem. Kompilátor z nich vytvoří vlastnosti `init`, konstruktor se stejným pořadím parametrů i metodu `Deconstruct`.

```csharp
public record Point(int X, int Y);

var p = new Point(3, 4);
Console.WriteLine(p);         // Point { X = 3, Y = 4 }
Console.WriteLine(p.X);       // 3

var (x, y) = p;               // rozklad (deconstruction)
Console.WriteLine(x + y);     // 7
```

Jeden řádek tak nahradí desítky řádků kódu třídy. Pro krátké datové typy jde o výchozí volbu. Rozklad do proměnných (`var (x, y) = p;`) si podrobněji vysvětlíme v kapitole o specifických konstrukcích.

Opakem jsou plně pojmenované záznamy, jejichž příklad je uveden na začátku kapitoly.

## Výrazy with

Protože jsou záznamy neměnné, nelze je změnit přiřazením do vlastnosti. Místo toho vytvoříme **upravenou kopii** pomocí výrazu **`with`**, který zkopíruje původní záznam a změní jen vyjmenované vlastnosti.

```csharp
var p1 = new Point(3, 4);
var p2 = p1 with { Y = 10 };

Console.WriteLine(p1);   // Point { X = 3, Y = 4 }, původní záznam se nezměnil
Console.WriteLine(p2);   // Point { X = 3, Y = 10 }
```

Kopie vznikla jedním výrazem a původní objekt zůstal nedotčen. Takový přístup je bezpečný při sdílení dat mezi více částmi programu, protože je nikdo nemůže nechtěně změnit.

## record struct a record class

Záznam může být referenčního i hodnotového typu. Zápis **`record class`** (nebo prostě `record`) vytváří záznam jako **třídu**, tedy referenční typ. Zápis **`record struct`** vytváří záznam jako **strukturu**, tedy hodnotový typ. Obě verze mají rovnost podle hodnot a podporují `with`. Rozdíl je v ukládání a kopírování: `record class` se předává odkazem a může být `null`, `record struct` se při přiřazení kopíruje.

```csharp
public record class Person(string Name);              // stejné jako record Person(...)
public readonly record struct Point(int X, int Y);      // hodnotový, neměnný
```

Vlastnosti pozičního `record struct` jsou ve výchozím stavu měnitelné, proto se doporučuje doplnit `readonly`, aby byl záznam skutečně neměnný. Pro `record class` jsou vlastnosti vždy `init`.

## Rozdíl mezi struct, class a record

Všechny tři možnosti shrnuje následující tabulka.

| Vlastnost       | `class`                        | `struct`        | `record` (class)  | `record struct`     |
| --------------- | ------------------------------ | --------------- | ----------------- | ------------------- |
| Druh typu       | referenční                     | hodnotový       | referenční        | hodnotový           |
| Porovnání `==`  | podle reference                | nutno definovat | podle hodnot      | podle hodnot        |
| `ToString`      | název typu                     | název typu      | vypíše vlastnosti | vypíše vlastnosti   |
| Výraz `with`    | ne                             | ne              | ano               | ano                 |
| Dědičnost       | ano                            | ne              | ano               | ne                  |
| Typické použití | objekty s chováním a identitou | malé hodnoty    | datové objekty    | malé datové hodnoty |

Praktické doporučení je takovéto. Pro objekty, které mají identitu a chování (účet, uživatel s měnícím se stavem), zvolíme třídu. Pro přenášení dat a hodnotové objekty zvolíme záznam. Struct nebo `record struct` použijeme jen pro malé a často vytvářené hodnoty, kde záleží na paměti a výkonu.

{% hint style="info" %}
Správněji je třeba říci, že `record class` je stále třída: pouze k ní kompilátor generuje další členy. Pokud záznam obsahuje referenční vlastnost, například seznam, `==` porovná její odkaz, a ne obsah seznamu.
{% endhint %}

## Shrnutí

**Záznam** (`record`) je typ určený k uchování dat, který má automaticky vygenerovanou rovnost podle hodnot, metodu `ToString` a podporu kopírování. Vytváříme jej buď klasickým zápisem s vlastnostmi `init`, nebo stručně jako **poziční záznam** `record Point(int X, int Y)`. Neměnné záznamy upravujeme výrazem **`with`**, který vytvoří upravenou kopii. Zápis `record class` vytváří referenční typ a `record struct` hodnotový. Třída se hodí pro objekty s chováním a identitou, `struct` pro malé hodnoty a záznam pro přenášená data s rovností podle obsahu.
