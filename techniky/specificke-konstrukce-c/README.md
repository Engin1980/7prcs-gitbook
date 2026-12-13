# Specifické konstrukce C\#

Jazyk C# nabízí řadu konstrukcí, které v jazycích jako Java nemají přímou obdobu nebo se zapisují jinak. Samy o sobě jsou drobné, ale v kódu je používáme neustále, takže je vhodné je znát. V této kapitole projdeme **n-tice** (_tuples_) a rozklad hodnot do proměnných, operátory pro práci s hodnotou `null`, operátory `nameof` a `typeof` a přetěžování operátorů. Dále klíčové slovo `var`, rozšiřující metody, parametry `in`, `out`, `ref` a `params`, inicializátory a indexery, operátory indexu a rozsahu a porovnávání podle vzorů. Na závěr stručně vysvětlíme generické typy a metody včetně omezení a variance. Pojmy jsou na sebe volně navázané, a proto je kapitola spíše přehledem nástrojů, ke kterým se budeme v dalších kapitolách vracet.

## Tuple

### Tuple a ValueTuple

**N-tice** (_tuple_) je jednoduchá struktura, která spojuje několik hodnot, i různých typů, do jedné hodnoty bez nutnosti deklarovat vlastní třídu. Vzniká v zápisu s kulatými závorkami a v C# je realizována strukturou `ValueTuple`, tedy hodnotovým typem. Hodí se zejména tehdy, když metoda potřebuje vrátit více hodnot najednou.

```csharp
(string, int) person = ("Eva", 30);
Console.WriteLine(person.Item1);   // Eva
Console.WriteLine(person.Item2);   // 30
```

Prvky nepojmenované n-tice jsou dostupné pod názvy `Item1`, `Item2` atd., což není příliš čitelné.

### Pojmenované a nepojmenované tuples

Prvkům n-tice lze přiřadit **jména**, což kód výrazně zpřehlední. Jména se uvádějí v deklaraci typu nebo při vytvoření hodnoty.

```csharp
(string Name, int Age) person = ("Eva", 30);
Console.WriteLine($"{person.Name} je stará {person.Age} let.");

static (int Min, int Max) FindExtremes(int[] numbers) =>
    (numbers.Min(), numbers.Max());

var result = FindExtremes(new[] { 4, 9, 2, 7 });
Console.WriteLine($"{result.Min} až {result.Max}");   // 2 až 9
```

Metoda `FindExtremes` vrací dvě hodnoty pod jmény `Min` a `Max`, aniž bychom vytvářeli vlastní třídu. Pro rozsáhlejší nebo často používané struktury je ale lepší záznam nebo třída.

### Deconstruction

**Rozklad** (_deconstruction_) rozdělí n-tici nebo objekt do samostatných proměnných jedním příkazem. Pokud některou hodnotu nepotřebujeme, zapíšeme místo proměnné podtržítko `_`, které ji zahodí.

```csharp
var (min, max) = FindExtremes(new[] { 4, 9, 2, 7 });
Console.WriteLine(min);    // 2

var (name, _) = person;    // druhý prvek ignorujeme
```

Rozkladu lze podrobit i vlastní typ, pokud mu přidáme metodu `Deconstruct`. Poziční záznamy ji mají automaticky, jak jsme viděli v kapitole o záznamech.

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [N-tice (value tuples)](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/builtin-types/value-tuples).
{% endhint %}

## Null handling

Hodnota `null` je zdrojem častých chyb, a proto C# nabízí několik operátorů, které s ní pracují stručně a bezpečně.

### Operátor null-coalescing (??)

Operátor **`??`** vrátí levý operand, pokud není `null`, jinak vrátí pravý. Slouží k určení výchozí hodnoty.

```csharp
string? name = null;
string display = name ?? "neznámé";
Console.WriteLine(display);   // neznámé
```

Operátor `??` lze **řetězit**: řetěz se vyhodnocuje zleva doprava a výsledkem je první operand, který není `null`. Hodí se pro postupné hledání hodnoty z několika zdrojů, například přezdívka, jméno a nakonec výchozí text.

```csharp
string? nickname = null;
string? name = null;
string? email = "eva@example.com";

string salutation = nickname ?? name ?? email ?? "neznámý";
Console.WriteLine(salutation);   // eva@example.com
```

Kompilátor zkusí `nickname`, ta je `null`, přejde na `name`, to je také `null`, a proto vrátí `email`. Pokud by byly všechny tři `null`, použije se poslední, nenulová hodnota `"neznámý"`.

### Operátor null-coalescing assignment (??=)

Operátor **`??=`** přiřadí hodnotu pouze tehdy, pokud je proměnná dosud `null`.

```csharp
string? text = null;
text ??= "výchozí";    // text je nyní "výchozí"
text ??= "jiná";       // beze změny, text už hodnotu má
```

Operátor `??=` nahrazuje často se opakující vzor „pokud ještě nic není, nastav výchozí hodnotu“. Dříve jsme museli psát podmínku, nyní stačí jediný příkaz. Typicky jej použijeme pro **líné vytvoření** objektu nebo pro doplnění výchozí hodnoty.

```csharp
// bez operátoru
if (text == null)
{
    text = "výchozí";
}

// s operátorem ??=
text ??= "výchozí";

// líná inicializace seznamu
List<string>? items = null;
items ??= new List<string>();    // vytvoří se jen jednou, při prvním použití
items.Add("první");
```

Zápis `text ??= x` je tedy zkratkou za `if (text == null) text = x;`. Pravá strana se vyhodnotí jen tehdy, když je levá `null`, a proto se zbytečně nevytváří objekty, které bychom nepoužili.

### Null-conditional operátor (?. a ?\[])

Operátor **`?.`** zavolá člen jen tehdy, pokud objekt není `null`, jinak celý výraz vrátí `null`. Podobně `?[]` zpřístupní prvek pole nebo kolekce. Vyhneme se tím `NullReferenceException` a opakovaným podmínkám.

```csharp
string? nickname = null;
int? length = nickname?.Length;          // null, nevznikne výjimka
Console.WriteLine(length ?? 0);           // 0

int[]? array = null;
int? first = array?[0];                   // null
```

Typ výsledku je nullable (`int?`), protože výraz může být prázdný. Operátory lze kombinovat: `person?.Address?.City ?? "neuvedeno"`.

Operátor `?.` lze řetězit také. Jakmile kdekoli v řetězu narazíme na `null`, zbytek řetězu se přeskočí a celý výraz vrátí `null`. Nejlépe je to vidět při srovnání kódu bez operátoru a s ním. Předpokládejme, že osoba může mít adresu a adresa může mít město:

```csharp
// bez operátoru ?.
string city1;
if (person != null && person.Address != null && person.Address.City != null)
{
    city1 = person.Address.City.ToUpper();
}
else
{
    city1 = "neuvedeno";
}

// s operátorem ?.
string city2 = person?.Address?.City?.ToUpper() ?? "neuvedeno";
```

Oba zápisy dělají totéž, ale druhý je výrazně kratší. Výraz `?.` se zastaví při prvním `null` a vrátí `null`, který poté nahradí operátor `??` výchozí hodnotou.

### Operátor null-forgiving (!)

Operátor **`!`** za výrazem říká kompilátoru: „vím, že hodnota není `null`, nevaruj mě.“ Nemá žádný účinek za běhu, jen potlačuje varování. Používáme jej střídmě, protože pokud se mýlíme, vznikne `NullReferenceException`.

```csharp
string? input = Console.ReadLine();
int length = input!.Length;   // slibujeme kompilátoru, že vstup není null
```

{% hint style="info" %}
Důvodem použití tohoto operátoru je zejména u typů, kdy nám instance naplňuje třetí strana (například nějaká knihovna), my víme, že hodnota nebude null, ale z našeho kontextu nejsme schopni zajistit kontrolu.
{% endhint %}

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Operátor ??, ??=](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/null-coalescing-operator), [Operátory ?. a ?[]](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/member-access-operators), [Nullable reference types](https://learn.microsoft.com/cs-cz/dotnet/csharp/nullable-references).
{% endhint %}

## Operátor nameof

Operátor **`nameof`** vrátí název proměnné, typu nebo členu jako text, který kompilátor ověří. Při přejmenování se proto změní spolu s kódem, na rozdíl od textu napsaného ručně. Využívá se u zpráv výjimek a při propojení vlastností.

```csharp
static void Greeting(string name)
{
    if (name == null)
        throw new ArgumentNullException(nameof(name));   // "name"
}
Console.WriteLine(nameof(Console.WriteLine));   // WriteLine
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Operátor nameof](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/nameof).
{% endhint %}

## Operátor typeof a GetType()

Operátor **`typeof(Kind)`** vrací objekt `Type`, který popisuje typ známý při psaní kódu. Metoda **`GetType()`** vrací skutečný typ konkrétního objektu za běhu. Liší se tedy tím, že `typeof` zadáváme názvem typu a `GetType` voláme na instanci.

```csharp
object o = "text";
Console.WriteLine(typeof(string));        // System.String
Console.WriteLine(o.GetType());           // System.String, skutečný typ objektu
Console.WriteLine(o.GetType() == typeof(string));   // True
Console.WriteLine(o.GetType().Name);      // String
```

Typy jsou základem reflexe, tedy zjišťování informací o typech za běhu, kterou zde podrobně rozebírat nebudeme.

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Operátor typeof](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/type-testing-and-cast), [Metoda Object.GetType](https://learn.microsoft.com/cs-cz/dotnet/api/system.object.gettype).
{% endhint %}

## Přetěžování operátorů, implicitní a explicitní typování

Vlastním typům lze přiřadit význam operátorů `+`, `-`, `==` a dalších pomocí statické metody s klíčovým slovem `operator`. Používáme jej tam, kde je význam operátoru přirozený a očekávatelný, například pro vektory, zlomky nebo peníze.

```csharp
readonly struct Vector
{
    public int X { get; }
    public int Y { get; }
    public Vector(int x, int y) { X = x; Y = y; }

    public static Vector operator +(Vector a, Vector b) => new(a.X + b.X, a.Y + b.Y);
    public override string ToString() => $"({X}, {Y})";
}

var v = new Vector(1, 2) + new Vector(3, 4);
Console.WriteLine(v);   // (4, 6)
```

Podobně lze definovat **konverzní operátory**. Klíčové slovo `implicit` vytvoří automatickou konverzi, `explicit` konverzi, která vyžaduje přetypování. Implicitní zvolíme jen tehdy, když nemůže dojít ke ztrátě informace.

```csharp
readonly struct Temperature
{
    public double Celsius { get; }
    public Temperature(double c) { Celsius = c; }

    public static implicit operator Temperature(double c) => new(c);
    public static explicit operator double(Temperature t) => t.Celsius;
}

Temperature t = 21.5;           // implicitní konverze z double
double d = (double)t;       // explicitní zpět
```

Pokud přetížíme `==`, musíme přetížit i `!=` a přepsat `Equals` a `GetHashCode`. Obecně je rozumné s přetěžováním šetřit.

Přetížit lze jen některé operátory. Přehled ukazuje následující tabulka.

<table><thead><tr><th width="247">Skupina</th><th width="142">Operátory</th><th>Poznámka</th></tr></thead><tbody><tr><td>Unární aritmetické a logické</td><td><code>+x</code>, <code>-x</code>, <code>!x</code>, <code>~x</code></td><td></td></tr><tr><td>Inkrement a dekrement</td><td><code>++</code>, <code>--</code></td><td>jeden zápis platí pro předponu i příponu</td></tr><tr><td>Pravdivost</td><td><code>true</code>, <code>false</code></td><td>udávají přetížení při vyhodnocení na <code>true</code>/<code>false</code>, například uvnitř <code>if</code>  podmínky; přetěžují se vždy společně</td></tr><tr><td>Binární aritmetické</td><td><code>+</code>, <code>-</code>, <code>*</code>, <code>/</code>, <code>%</code></td><td></td></tr><tr><td>Bitové a logické</td><td><code>&#x26;</code>, <code>|</code>, <code>^</code></td><td></td></tr><tr><td>Posuny</td><td><code>&#x3C;&#x3C;</code>, <code>>></code>, <code>>>></code></td><td>druhý operand je <code>int</code></td></tr><tr><td>Porovnání</td><td><code>==</code> a <code>!=</code>, <code>&#x3C;</code> a <code>></code>, <code>&#x3C;=</code> a <code>>=</code></td><td>vždy v párech</td></tr><tr><td>Konverze</td><td><code>implicit</code>, <code>explicit</code></td><td>vytvářejí konverzi typu</td></tr></tbody></table>

Operátory porovnání se přetěžují vždy po dvojicích: kdo definuje `==`, musí definovat i `!=`, a stejně tak `<` s `>` a `<=` s `>=`. Složené operátory jako `+=` se odvodí z binárních operátorů, takže jejich přetížení zvlášť většinou nepotřebujeme. Nejnovější verze jazyka umožňují definovat je i samostatně pro úsporu alokací. Operátory `&&` a `||` nelze přetížit přímo, ale vyhodnocují se pomocí přetížených `&`, `|`, `true` a `false`.

**Nelze přetížit** operátory přiřazení `=`, přístupu ke členu `.`, podmíněný operátor `?:`, `??`, `?.`, `new`, `is`, `as`, `typeof`, `sizeof`, `default`, ani volání `()` a indexování `[]`. Pro indexování slouží **indexery** a pro volání pomocí konverzí odpovídající konverzní operátory.

Konverzní operátory mají zvláštní zápis, protože místo symbolu nesou název cílového typu a klíčové slovo `implicit` nebo `explicit`, jak jsme viděli v ukázce výše. Přesný výčet najdeme v [dokumentaci přetížení operátorů](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/operator-overloading).

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Přetěžování operátorů](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/operator-overloading), [Uživatelem definované konverze](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/user-defined-conversion-operators).
{% endhint %}

## Klíčové slovo var a implicitní typování

Klíčové slovo **`var`** nechá kompilátor odvodit typ lokální proměnné z přiřazené hodnoty. Typ je přitom určen už při překladu a dále se nemění, proto nejde o dynamické typování. Hodí se u dlouhých názvů typů a u anonymních typů.

```csharp
var number = 42;                       // int
var list = new List<string>();      // List<string>
// number = "text";                    // chyba kompilace, number je int
```

Doporučujeme používat `var` tam, kde je typ zřejmý z pravé strany, a jinde psát typ výslovně kvůli čitelnosti.

{% hint style="info" %}
Je třeba si uvědomit, že `var` zachovává typovou bezpečnost. Typ proměnné je známý a jasně daný, jen se odvozuje v době kompilace z kontextu.

Je to rozdíl oproti kličovému slovu `dynamic` (které zde v opoře neuvádíme) a do kterého obecně lze vložit cokoliv.
{% endhint %}

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Implicitně typované lokální proměnné](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/statements/declarations).
{% endhint %}

## Extension Methods

**Rozšiřující metody** (_extension methods_) umožňují přidat typu novou metodu, aniž bychom upravovali jeho zdrojový kód nebo od něj dědili. Deklarují se jako statická metoda ve statické třídě a první parametr je označen klíčovým slovem `this`. Volají se potom stejně jako běžné metody instance.

```csharp
static class StringExtensions
{
    public static int WordCount(this string text) =>
        text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
}

Console.WriteLine("Ahoj krásný světe".WordCount());   // 3
```

Metoda `WordCount` se tváří jako členská metoda typu `string`, přestože je definována jinde. Na rozšiřujících metodách stojí také LINQ, které si ukážeme v kapitole o kolekcích.

Rozšiřující metodu lze deklarovat jen ve **statické, nevnořené a negenerické třídě** a volající ji uvidí jen tehdy, pokud má ve zdrojovém souboru `using` jejího jmenného prostoru. Proto se rozšiřující metody často umisťují do vlastního jmenného prostoru a třídy s názvem končícím na `Extensions`. Používají se k doplnění cizích typů (`string`, `List<T>`, rozhraní), a také k vytvoření vlastní „sady nástrojů“ pro konkrétní kolekci, jako to dělá LINQ pro `IEnumerable<T>`.

Rozšiřující metody mají několik nástrah, o kterých je třeba vědět:

* **Instanční metoda vyhrává.** Pokud typ již obsahuje metodu stejného jména a podpisu, kompilátor vždy zvolí ji a rozšiřující metoda se tiše ignoruje. Pokud později nová verze typu přidá metodu stejného jména, změní se chování programu bez varování.
* **Nejde o dědičnost ani polymorfismus.** Rozšiřující metoda je jen syntaktický cukr nad statickou metodou, která se vybírá při překladu podle statického typu proměnné. Nemá přístup k soukromým členům a nelze ji přepsat v potomcích.
* **Volání na `null`.** Protože jde ve skutečnosti o statickou metodu, lze ji zavolat i na proměnné s hodnotou `null`. Výjimka se pak vyvolá až uvnitř metody, kterou musíme ošetřit.
* **Kolize jmen.** Pokud dvě importované třídy obsahují rozšiřující metodu stejného jména pro stejný typ, kompilátor ohlásí nejednoznačnost.
* **Čitelnost.** Rozšiřující metody se ve zdrojovém kódu tváří jako členy typu, takže hůře poznáme, kde jsou definovány. Nepřehánějte jejich množství.

```csharp
static class StringExtensions
{
    public static bool IsEmpty(this string? text) =>
        string.IsNullOrWhiteSpace(text);
}

string? input = null;
Console.WriteLine(input.IsEmpty());   // True, metoda funguje i na null
```

Ukázka využívá poslední bod: protože `IsEmpty` je statická metoda, `null` ji nezastaví. Takové chování je pro metodu, kterou jsme tak navrhli, užitečné, ale pro jiné metody může být překvapivé.

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Rozšiřující metody](https://learn.microsoft.com/cs-cz/dotnet/csharp/programming-guide/classes-and-structs/extension-methods).
{% endhint %}

## In, out a ref parametry, Params collections

Parametry se standardně předávají **hodnotou**. To znamená, že po pouštění funkce se původní volaná hodnota nemění.

Pro jiné způsoby slouží modifikátory:

* Parametr **`ref`** předá odkaz na proměnnou volajícího, takže metoda může její hodnotu změnit. Uvnitř metody tedy může dojít ke změně parametru a zároveň se tato změna vypropaguje ven z volané metody.
* Parametr **`out`** slouží k vrácení další hodnoty a metoda jej musí nastavit.
* Parametr **`in`** předává odkaz pouze pro čtení, což se hodí u velkých struktur.

Modifikátor se uvádí i při volání (kromě `in`).

```csharp
static void DoubleIt(ref int x) => x *= 2;

static bool TryDivide(int a, int b, out int result)
{
    if (b == 0) { result = 0; return false; }
    result = a / b;
    return true;
}

int n = 5;
DoubleIt(ref n);
Console.WriteLine(n);                       // 10

if (TryDivide(10, 2, out int quotient))
    Console.WriteLine(quotient);               // 5
```

Z metody `TryDivide` vracíme zároveň úspěch i výsledek. Stejný princip používá `int.TryParse`. Klíčové slovo **`params`** umožňuje předat proměnný počet argumentů. Moderní jazyk dovoluje použít `params` i s kolekcemi, nejen s poli.

```csharp
static int Sum(params int[] numbers) => numbers.Sum();
Console.WriteLine(Sum(1, 2, 3, 4));   // 10
Console.WriteLine(Sum());             // 0
```

{% hint style="warning" %}
Parametry `ref`, `out` a `in` nelze použít v metodách označených `async` ani v iterátorech (`yield return`). Důvodem je, že asynchronní metoda se po `await` může obnovit později a na jiném vlákně, ale odkaz na proměnnou na zásobníku volajícího by v té době už nemusel být platný. Proto se těmto parametrům v moderním kódu snažíme vyhýbat a výsledky vracíme návratovou hodnotou, nejčastěji n-ticí nebo malým záznamem (`record`). Například místo `bool TryDivide(int a, int b, out int result)` zvolíme `(bool Success, int Result) TryDivide(int a, int b)`. Jak se `async` metody chovají, vysvětluje kapitola [asynchronni-programovani](../asynchronni-programovani/ "mention").
{% endhint %}

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Parametry metod (ref, out, in, params)](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/keywords/method-parameters).
{% endhint %}

## Object a collection initializers

**Inicializátor objektu** nastaví vlastnosti hned při vytvoření objektu ve složených závorkách. **Inicializátor kolekce** naplní kolekci prvky. Obojí zkracuje zápis.

```csharp
var person = new Person { Name = "Eva", Age = 30 };

var numbers = new List<int> { 1, 2, 3 };
var dictionary = new Dictionary<string, int>
{
    ["jedna"] = 1,
    ["dva"] = 2
};
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Inicializátory objektů a kolekcí](https://learn.microsoft.com/cs-cz/dotnet/csharp/programming-guide/classes-and-structs/object-and-collection-initializers).
{% endhint %}

## Indexery

**Indexer** umožňuje přistupovat k objektu zápisem s hranatými závorkami jako k poli. Deklaruje se pomocí `this[...]` a podobá se vlastnosti, může mít libovolný typ indexu.

```csharp
class Weekly
{
    private readonly string[] days = { "Po", "Út", "St", "Čt", "Pá", "So", "Ne" };

    public string this[int index]
    {
        get => days[index];
        set => days[index] = value;
    }
}

var t = new Weekly();
Console.WriteLine(t[2]);   // St
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Indexery](https://learn.microsoft.com/cs-cz/dotnet/csharp/programming-guide/indexers/).
{% endhint %}

## Index a Range operátory

Operátor **`^`** (index od konce) označuje pozici od konce kolekce, takže `^1` je poslední prvek. Operátor **`..`** (rozsah) vybere souvislou část. Rozsah zahrnuje začátek a vylučuje konec.

```csharp
int[] array = { 10, 20, 30, 40, 50 };

Console.WriteLine(array[^1]);                         // 50
Console.WriteLine(string.Join(",", array[1..3]));     // 20,30
Console.WriteLine(string.Join(",", array[..2]));      // 10,20
Console.WriteLine(string.Join(",", array[^2..]));     // 40,50

string s = "Programování";
Console.WriteLine(s[..7]);                           // Program
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Indexy a rozsahy](https://learn.microsoft.com/cs-cz/dotnet/csharp/tutorials/ranges-indexes).
{% endhint %}

## Pattern matching

**Porovnávání podle vzorů** (_pattern matching_) umožňuje zkontrolovat tvar nebo vlastnosti hodnoty a zároveň z ní získat části. Existuje řada typů vzorů: typový (`is string s`), konstantní (`is 5`), relační (`is > 10`), logické (`and`, `or`, `not`) a další.

### is a switch expressions

Operátor `is` vzor testuje, `switch` výraz podle vzorů vybírá hodnotu.

```csharp
static string Description(object o) => o switch
{
    int n when n < 0 => "záporné číslo",
    int n => $"číslo {n}",
    string s => $"text délky {s.Length}",
    null => "nic",
    _ => "něco jiného"
};

Console.WriteLine(Description(-5));        // záporné číslo
Console.WriteLine(Description("Ahoj"));    // text délky 4
```

Podmínka `when` v první větvi upřesňuje vzor. Podtržítko `_` zachytí vše ostatní. Pořadí větví je důležité, protože se vybírá první odpovídající.

```csharp
static string Grade(int body) => body switch
{
    >= 90 => "A",
    >= 75 => "B",
    >= 50 => "C",
    _ => "F"
};
```

Relační vzory `>=` zjednodušují řetězce podmínek.

### Operátor is not

Operátor **`is not`** testuje, že hodnota vzoru neodpovídá. Nejčastěji se používá pro kontrolu `null`.

```csharp
if (person is not null)
{
    Console.WriteLine(person.Name);
}
if (o is not string)
{
    Console.WriteLine("Není to text.");
}
```

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Pattern matching](https://learn.microsoft.com/cs-cz/dotnet/csharp/fundamentals/functional/pattern-matching), [Výrazy a příkazy switch](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/switch-expression).
{% endhint %}

## Generické typy a metody

**Generika** umožňují psát kód nezávislý na konkrétním typu. Typový parametr se uvádí v lomených závorkách a při použití se nahradí skutečným typem. Typová kontrola probíhá už při překladu a nevzniká boxing, jak tomu bylo u dřívějších negenerických kolekcí. Nejznámějším příkladem je `List<T>`.

Generika lze použít na dvou místech: u **třídy** (nebo struktury, rozhraní) a u **metody**. Liší se tím, co určují. Typový parametr třídy platí pro celou třídu a zvolí se při vytvoření objektu. Typový parametr metody platí jen pro jedno volání.

### Generická třída

Typový parametr třídy zapíšeme za její název. Všechny členy třídy jej mohou používat. Při vytvoření instance uvedeme konkrétní typ a z `Box<T>` se stane například `Box<string>`.

```csharp
class Box<T>
{
    public T Content { get; set; } = default!;

    public void Print() => Console.WriteLine($"V krabici je: {Content}");
}

var gift = new Box<string> { Content = "dárek" };
var number = new Box<int> { Content = 42 };

gift.Print();   // V krabici je: dárek
number.Print();   // V krabici je: 42
// gift.Content = 5;   // chyba kompilace, Content je string
```

Každý uzavřený typ (`Box<string>`, `Box<int>`) se chová jako samostatný typ s kontrolou typů při překladu. Takto fungují i kolekce `List<T>` nebo `Dictionary<TKey, TValue>`. Generickou třídu zvolíme tehdy, když typ potřebuje **uchovávat** data libovolného typu nebo s nimi pracovat napříč více členy.

### Generická metoda

Typový parametr metody zapíšeme za její název. Kompilátor jej obvykle odvodí z argumentů, takže jej při volání nemusíme uvádět.

```csharp
static void Swap<T>(ref T a, ref T b)
{
    (a, b) = (b, a);
}

int x = 1, y = 2;
Swap(ref x, ref y);                    // T je odvozeno jako int
Console.WriteLine($"{x}, {y}");         // 2, 1

string s1 = "první", s2 = "druhý";
Swap<string>(ref s1, ref s2);          // typ lze uvést i výslovně
```

Metoda `Swap` funguje pro libovolný typ, přičemž typ `T` si kompilátor odvodí z argumentů.

Motivací pro generickou metodu místo generické třídy je situace, kdy **operace je obecná, ale třída kolem ní nikoli**. Pomocná funkce typu `Swap`, `Max` nebo `FindFirst` nepotřebuje uchovávat žádná data. Kdybychom ji vložili do generické třídy `Helper<T>`, museli bychom při každém volání nejprve vybrat typ (`Helper<int>.Swap(...)`) a pro každý typ by existovala jiná třída. U generické metody může jedna běžná (i statická) třída obsahovat několik metod s různými typovými parametry a každá z nich se zvolí podle svých argumentů při volání. Třída a metoda lze samozřejmě kombinovat: generická třída může mít generickou metodu s vlastním parametrem `TOther`.

### Omezení generických typů (where)

Klauzule **`where`** omezí, jaké typy lze za parametr dosadit, a tím umožní používat jejich členy. Lze požadovat například, aby typ byl třída (`class`), struktura (`struct`), měl bezparametrický konstruktor (`new()`), dědil z určité třídy nebo implementoval rozhraní.

```csharp
static T Greater<T>(T a, T b) where T : IComparable<T>
{
    return a.CompareTo(b) >= 0 ? a : b;
}

Console.WriteLine(Greater(3, 7));          // 7
Console.WriteLine(Greater("a", "b"));      // b
```

Bez omezení by kompilátor nevěděl, že typ `T` má metodu `CompareTo`, a ohlásil by chybu. Nejběžnější omezení shrnuje následující přehled s ukázkami.

<table><thead><tr><th width="270">Omezení</th><th>Význam</th></tr></thead><tbody><tr><td><code>where T : class</code></td><td><code>T</code> musí být referenční typ</td></tr><tr><td><code>where T : struct</code></td><td><code>T</code> musí být hodnotový typ, který nemůže být <code>null</code></td></tr><tr><td><code>where T : new()</code></td><td><code>T</code> musí mít veřejný bezparametrický konstruktor</td></tr><tr><td><code>where T : Animal</code></td><td><code>T</code> musí být třída <code>Animal</code> nebo její potomek</td></tr><tr><td><code>where T : IComparable&#x3C;T></code></td><td><code>T</code> musí implementovat dané rozhraní</td></tr><tr><td><code>where T : notnull</code></td><td><code>T</code> nesmí být typ povolující <code>null</code></td></tr></tbody></table>

```csharp
// class a struct: omezení na druh typu
static void Print<T>(T value) where T : class
{
    Console.WriteLine(value?.ToString() ?? "null");   // T může být null
}

static T? GetOrDefault<T>(T? value, T defaultValue) where T : struct
{
    return value ?? defaultValue;      // T? je Nullable<T>, dává smysl jen u struktur
}

// new(): můžeme vytvořit instanci pomocí new T()
static T CreateNew<T>() where T : new()
{
    return new T();
}

// omezení na třídu: můžeme volat její členy
static void Introduce<T>(T animal) where T : Animal
{
    Console.WriteLine(animal.Name);
}

// více omezení najednou, oddělených čárkou; new() musí být poslední
static T Create<T>() where T : Animal, IComparable<T>, new()
{
    return new T();
}

var list = CreateNew<List<int>>();        // List<int> má bezparametrický konstruktor
Console.WriteLine(GetOrDefault<int>(null, 5));   // 5
```

Omezení `class` a `struct` se hodí tehdy, když se kód liší u referenčních a hodnotových typů, například práce s `null`. Omezení `new()` použijeme, když generická metoda nebo třída potřebuje sama vytvářet instance. Omezení na třídu nebo rozhraní je nejběžnější, protože právě ono kompilátoru prozradí, které členy může kód na `T` volat. Parametrů s omezeními může být více, každý má vlastní klauzuli `where`. Další omezení najdeme v [dokumentaci](https://learn.microsoft.com/cs-cz/dotnet/csharp/programming-guide/generics/constraints-on-type-parameters).

### Variance generických typů (in, out)

**Variance** určuje, zda lze generický typ s odvozeným argumentem použít tam, kde se očekává typ s obecnějším argumentem. Parametr označený **`out`** (kovariance) se smí v rozhraní jen vracet, a proto lze `IEnumerable<Dog>` použít jako `IEnumerable<Animal>`. Parametr označený **`in`** (kontravariance) se smí jen přijímat, takže lze `Action<Animal>` použít jako `Action<Dog>`.

```csharp
IEnumerable<Dog> dogs = new List<Dog>();
IEnumerable<Animal> animals = dogs;     // kovariance, platí díky out T

Action<Animal> action = z => Console.WriteLine(z);
Action<Dog> dogAction = action;           // kontravariance, platí díky in T
```

Třída `List<T>` variance nepodporuje, protože T se u ní vrací i přijímá. Variance je pokročilé téma, jehož důsledky uvidíme spíš při čtení cizího kódu než při psaní vlastního.

{% hint style="info" %}
Více informací najdete v dokumentaci Microsoft Learn: [Generika](https://learn.microsoft.com/cs-cz/dotnet/csharp/fundamentals/types/generics), [Omezení typových parametrů](https://learn.microsoft.com/cs-cz/dotnet/csharp/programming-guide/generics/constraints-on-type-parameters), [Kovariance a kontravariance](https://learn.microsoft.com/cs-cz/dotnet/csharp/programming-guide/concepts/covariance-contravariance/).
{% endhint %}

## Shrnutí

**N-tice** (`ValueTuple`) spojují více hodnot, mohou mít jména a lze je rozložit do proměnných (**deconstruction**). Pro práci s `null` slouží operátory `??`, `??=`, `?.`, `?[]` a `!`. Operátor `nameof` vrací název prvku jako text a `typeof` a `GetType()` informace o typu. **Přetěžování operátorů** a konverzní operátory `implicit` a `explicit` dávají vlastním typům přirozené chování. Klíčové slovo `var` odvozuje typ při překladu, **rozšiřující metody** doplňují typy o nové metody, parametry `ref`, `out`, `in` a `params` upravují způsob předávání argumentů. **Inicializátory** zkracují vytváření objektů a kolekcí, **indexery** umožňují zápis `objekt[i]`, operátory `^` a `..` zjednodušují práci s pozicemi a rozsahy. **Pattern matching** s `is`, `is not` a `switch` výrazy zjednodušuje podmíněnou logiku. **Generika** s omezeními `where` a **variancí** `in` a `out` umožňují psát typově bezpečný obecný kód. Další jazykové prvky najdete v [specificke-konstrukce-c-rozsireni.md](specificke-konstrukce-c-rozsireni.md "mention").
