# Referenční datové typy

Většina programů v C# pracuje s objekty: studenty, účty, objednávkami nebo okny aplikace. Objekty jsou instancemi tříd, tedy **referenčních typů**, a chovají se jinak než hodnoty z předchozí kapitoly. Proměnná neobsahuje samotný objekt, ale odkaz na něj, což má důsledky pro kopírování, předávání do metod a také pro hodnotu `null`, tedy „odkaz na nic“. V této kapitole si ukážeme, co jsou referenční typy, jak se deklaruje třída, jak se vytváří její instance operátorem `new` a jak funguje práce s referencemi. Vysvětlíme také hodnotu `null` a v C# zavedený mechanismus **nullable reference types**, který pomáhá chybám s `null` předcházet.

## Referenční datové typy

**Referenční typ** (_reference type_) je typ, jehož proměnná uchovává odkaz na objekt umístěný na haldě. Patří sem třídy (`class`), rozhraní, delegáty, pole a také `string`. Samotný objekt vzniká operátorem `new` a o uvolnění jeho paměti se stará Garbage Collector, jakmile na něj neukazuje žádný odkaz. Rozdíl oproti hodnotovým typům jsme naznačili v kapitole o datových typech a shrnuje jej následující schéma.

```mermaid
flowchart LR
    subgraph Z["Zásobník"]
        A["o1 (odkaz)"]
        B["o2 (odkaz)"]
    end
    subgraph H["Halda"]
        C["Objekt Osoba: Jmeno = Eva"]
    end
    A --> C
    B --> C
```

Referenční typy se dělí podobně jako hodnotové. Rozlišujeme typy, které nemohou být `null`, a jejich nullable varianty, které označujeme otazníkem (`string?`). Mezi referenční typy patří **třídy** (včetně vestavěných `object` a `string`), **rozhraní** (*interfaces*), **pole** (*arrays*), **delegáty** a typ `dynamic`. Třídy známe z dřívějších kapitol, rozhraním se věnuje samostatná kapitola, pole a delegáty ukážeme dále. Všechny tyto typy mají společné, že proměnná obsahuje jen odkaz na objekt na haldě. Schéma doplňuje přesný zápis v gramatice jazyka.

```mermaid
flowchart TB
    R["Referenční typy"] --> N["Bez null"]
    R --> NN["Nullable (např. string?)"]
    N --> C["Třídy (včetně object a string)"]
    N --> I["Rozhraní"]
    N --> A["Pole"]
    N --> D["Delegáty"]
    N --> Y["dynamic"]
```

```antlr
reference_type
    : non_nullable_reference_type
    | nullable_reference_type
    ;

non_nullable_reference_type
    : class_type
    | interface_type
    | array_type
    | delegate_type
    | 'dynamic'
    ;

class_type
    : type_name
    | 'object'
    | 'string'
    ;

interface_type
    : type_name
    ;

array_type
    : array_type nullable_type_annotation rank_specifier+
    | non_array_type rank_specifier+
    ;

non_array_type
    : non_array_non_nullable_type nullable_type_annotation?
    | pointer_type      // unsafe code support
    ;

non_array_non_nullable_type
    : non_nullable_value_type
    | class_type
    | interface_type
    | delegate_type
    | 'dynamic'
    | type_parameter
    ;

rank_specifier
    : '[' ','* ']'
    ;

delegate_type
    : type_name
    ;

nullable_reference_type
    : non_nullable_reference_type nullable_type_annotation
    ;

nullable_type_annotation
    : '?'
    ;
```

Členění je převzato ze [specifikace jazyka C#](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/types#82-reference-types).

## Třída, objekt a instance

**Třída** je předpis, který popisuje, jaká data (pole, vlastnosti) a jaké chování (metody) budou mít objekty daného typu. **Objekt** neboli **instance třídy** je konkrétní realizace tohoto předpisu vytvořená za běhu programu. Z jedné třídy lze vytvořit libovolný počet instancí a každá má vlastní data. Principy tříd známe z Javy, proto si ukážeme jen zápis v C#.

```csharp
class Osoba
{
    public string Jmeno { get; set; } = "";
    public int Vek { get; set; }

    public void Predstav()
    {
        Console.WriteLine($"Jmenuji se {Jmeno} a je mi {Vek} let.");
    }
}
```

Třída `Osoba` má dvě vlastnosti a jednu metodu. Samotná deklarace ještě žádný objekt nevytváří, jen popisuje, jak bude vypadat.

## Vytvoření instance pomocí operátoru new

Instanci vytvoříme operátorem **`new`**, který na haldě vyhradí paměť, zavolá konstruktor třídy a vrátí odkaz na nový objekt. Hodnoty vlastností lze nastavit hned při vytvoření pomocí **inicializátoru objektu**.

```csharp
Osoba eva = new Osoba();
eva.Jmeno = "Eva";
eva.Vek = 30;
eva.Predstav();      // Jmenuji se Eva a je mi 30 let.

var jan = new Osoba { Jmeno = "Jan", Vek = 25 };   // inicializátor objektu
jan.Predstav();
```

První způsob nejprve vytvoří objekt a poté nastaví vlastnosti, druhý zápis to provede jedním výrazem. Od nové verze jazyka lze typ za `new` vynechat, pokud je znám z deklarace: `Osoba petr = new() { Jmeno = "Petr" };`.

## Reference a práce s referencemi

Proměnná referenčního typu obsahuje pouze odkaz. Přiřazením jedné proměnné do druhé se tedy **kopíruje odkaz**, nikoli objekt, takže obě proměnné poté ukazují na tentýž objekt. Změna provedená přes jednu proměnnou je viditelná i přes druhou.

```csharp
var a = new Osoba { Jmeno = "Eva", Vek = 30 };
var b = a;               // b ukazuje na stejný objekt
b.Vek = 31;

Console.WriteLine(a.Vek);   // 31, objekt je jediný

b = new Osoba { Jmeno = "Jan", Vek = 25 };   // b nyní ukazuje na jiný objekt
Console.WriteLine(a.Jmeno);   // Eva, původní objekt zůstal beze změny
```

Přiřazení `b = new Osoba...` změnilo pouze to, na co ukazuje `b`. Původní objekt zůstal, protože na něj stále ukazuje `a`. Totéž platí při předávání do metod: metoda dostane kopii odkazu, a proto může změnit **obsah** objektu, ale nemůže změnit, na co ukazuje proměnná volajícího.

```csharp
static void Zestarni(Osoba o)
{
    o.Vek++;                          // změna objektu se projeví venku
    o = new Osoba { Vek = 99 };       // změna lokálního odkazu se nepromítne
}

Zestarni(a);
Console.WriteLine(a.Vek);   // 32
```

První řádek metody změnil objekt, na který ukazuje i `a`. Druhý řádek jen přesměroval lokální parametr `o` na nový objekt, což volajícího neovlivní.

{% hint style="warning" %}
Častá chyba začátečníků: domnívat se, že `var b = a;` vytvoří kopii objektu. Kopii objektu musíme vytvořit sami, například novým objektem s opsanými hodnotami nebo jiným mechanismem (viz záznamy a `with`).
{% endhint %}

## Null reference

Hodnota **`null`** znamená, že proměnná referenčního typu **neukazuje na žádný objekt**. Je to výchozí hodnota referenčních polí a vlastností, pokud jim nepřiřadíme jiný objekt. Pokus pracovat s členem objektu přes `null` odkaz skončí chybou za běhu, o které bude řeč v rozšiřující části.

```csharp
Osoba? nikdo = null;
Console.WriteLine(nikdo == null);        // True

if (nikdo != null)
{
    nikdo.Predstav();                    // bezpečné, volá se jen při existenci objektu
}
```

Před použitím odkazu, který může být `null`, proto jeho hodnotu testujeme. Zkrácené operátory pro práci s `null` (`?.`, `??`) si ukážeme v kapitole o specifických konstrukcích C#.

## Nullable Reference Types

Chyby způsobené `null` patří mezi nejčastější v celém programování. Od verze C# 8 proto existuje mechanismus **nullable reference types** (NRT), který tyto chyby pomáhá odhalit už při překladu. Když je zapnutý (v šabloně nových projektů je zapnutý, viz `<Nullable>enable</Nullable>` v `.csproj`), platí jednoduché pravidlo: proměnná referenčního typu **bez otazníku** (`string`, `Osoba`) nesmí obsahovat `null`, a proměnná **s otazníkem** (`string?`, `Osoba?`) smí. Kompilátor pak hlídá, zda s hodnotou, která může být `null`, nepracujeme bez kontroly, a vypisuje varování.

```csharp
string jmeno = "Eva";
// jmeno = null;          // varování: null do typu, který null nepřipouští

string? prezdivka = null; // povoleno, otazník značí možný null
// int delka = prezdivka.Length;   // varování: možný null

if (prezdivka != null)
{
    Console.WriteLine(prezdivka.Length);   // kompilátor ví, že tady null není
}
```

Jde o kontrolu při překladu, běhové chování se nemění. Znamená to, že i bez otazníku může být hodnota `null` například při nastavení z cizího kódu, ale kompilátor nás na rizikové situace upozorní. Pro nové projekty doporučujeme mít NRT zapnuté.

{% hint style="info" %}
Nepleťme si `int?` a `string?`. Pro hodnotové typy (`int?`) jde o skutečný jiný typ `Nullable<int>`, pro referenční typy (`string?`) jde jen o anotaci pro kompilátor.
{% endhint %}

{% hint style="info" %}
Kompilátor nullovatelné referenční typy hlídá jen na úrovni varování - warning. Kód tedy půjde zkompilovat. Přesto doporučujeme se těmto zbytečným warningům vyhýbat a kód psát čistě.
{% endhint %}

## Shrnutí

**Referenční typy** (třídy, rozhraní, pole, `string`) uchovávají odkaz na objekt na haldě. **Třída** je předpis a **objekt** (instance) jeho konkrétní realizace, kterou vytváříme operátorem `new`, případně s inicializátorem objektu. Při přiřazení a předání do metody se kopíruje **odkaz**, takže více proměnných může ukazovat na tentýž objekt. Hodnota **`null`** znamená, že odkaz neukazuje na žádný objekt. **Nullable reference types** (`string?`) pomáhají chybám s `null` předcházet už při překladu. Další témata, jako **automatické vlastnosti**, **init-only vlastnosti**, vnořené třídy, `NullReferenceException` a kompozici objektů, najdete v [rozšiřující části](referencni-datove-typy-rozsireni.md).
