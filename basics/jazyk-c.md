# Jazyk C\#

V předchozích kapitolách jsme si představili platformu .NET a vývojové prostředí. Nyní se podíváme na samotný programovací jazyk **C#**, ve kterém budeme programy psát. Předpokládáme, že už s nějakým jazykem podobným Javě nebo C máte zkušenost, proto základní myšlenky programování jen připomínáme a soustředíme se na to, jak se vyjadřují v C#. Řekneme si, jak jazyk vznikl a čím se vyznačuje, jak vypadá základní stavba programu a odkud se program spouští. Poté projdeme základní stavební prvky: identifikátory, proměnné a konstanty, operátory, podmíněné příkazy a cykly. Ukážeme si vstup a výstup v konzoli, zápis komentářů včetně dokumentačních a nakonec pravidla pojmenování, kterými se C# programátoři běžně řídí.

## Historie a vývoj jazyka C#

Jazyk C# vznikl na přelomu tisíciletí ve společnosti Microsoft pod vedením Anderse Hejlsberga a vyšel společně s první verzí .NET Frameworku. Při návrhu se inspiroval jazyky C++ a Java, ale s cílem být jednodušší a lépe propojený s platformou .NET. Od té doby se jazyk vyvíjí pravidelně a každá nová verze přináší nové konstrukce, například generické typy, LINQ, `async`/`await` nebo záznamy (*records*). Nová verze jazyka vychází spolu s každou verzí .NET a pro každou verzi .NET existuje jedna odpovídající verze C#. Přehled verzí a novinek najdete v [dokumentaci jazyka](https://learn.microsoft.com/dotnet/csharp/whats-new/).

## Vlastnosti a charakteristika jazyka C#

C# je **objektově orientovaný** jazyk, ve kterém je kód organizován do tříd a objektů. Je **staticky a silně typovaný**, což znamená, že typ každé proměnné je znám při překladu a kompilátor hlídá jeho dodržování. Zdrojový kód se překládá do mezijazyka IL, který provádí běhové prostředí CLR, jak jsme si ukázali v první kapitole. Paměť spravuje Garbage Collector, a programátor ji proto neuvolňuje ručně. Jazyk rozlišuje velká a malá písmena (*case sensitive*). Přestože je původně objektový, podporuje i prvky funkcionálního programování, například lambda výrazy a LINQ. Pro programátora, který zná Javu, bude řada konstrukcí povědomá; rozdíly na ně upozorníme v příslušných kapitolách.

## Základní syntaxe jazyka C#

Syntaxe C# vychází z jazyka C. Příkazy se ukončují **středníkem**, bloky kódu se uzavírají do **složených závorek** `{ }` a mezery ani odsazení nemají význam pro překladač, ale zvyšují čitelnost. Kompilátor nerozlišuje počet mezer ani zalomení řádků; příkaz může zabírat více řádků a více příkazů může být na jednom řádku. Čitelný kód ale zapisujeme jeden příkaz na řádek a vnořené bloky odsazujeme.

```csharp
int a = 5;
int b = 7;
Console.WriteLine(a + b);
```

První dva řádky vytvoří proměnné `a` a `b` s hodnotami 5 a 7 a poslední vypíše jejich součet, tedy `12`. Každý příkaz končí středníkem, jehož zapomenutí patří mezi nejčastější chyby při kompilaci.

## Struktura programu v C#

### Základní stavba programu

Kód v C# se člení do několika úrovní. Nejmenší jednotkou je **příkaz** (*statement*). Příkazy tvoří těla **metod**, metody patří do **tříd** a třídy se sdružují do **jmenných prostorů** (*namespaces*). Programy se dělí do **souborů** `.cs` a **projektů**. V tradičním zápisu proto může program vypadat takto:

```csharp
using System;

namespace PrvniProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ahoj, světe");
        }
    }
}
```

Příkaz `using System;` zpřístupní typy ze jmenného prostoru `System`, ve kterém leží i třída `Console`. Pomocí `namespace` určíme jmenný prostor našeho kódu, třída `Program` obsahuje metodu `Main` a ta obsahuje samotný příkaz. Názvy tříd a jmenných prostorů se řídí konvencemi popsanými na konci kapitoly.

### Metoda Main a vstupní bod aplikace

**Vstupní bod** (*entry point*) aplikace je místo, kde program začíná. V C# je jím statická metoda `Main`. Běhové prostředí ji zavolá po spuštění a program skončí, když se metoda dokončí. Metoda může vracet `void` nebo `int` (návratový kód programu) a může přijímat pole textů `string[] args` s parametry z příkazové řádky. V jednom programu smí existovat právě jedna metoda `Main`.

### Top-level statements

Zápis výše je pro jednoduchý program zbytečně rozsáhlý. Od verze C# 9 proto existuje zjednodušení zvané **top-level statements**, ve kterém se příkazy zapíší přímo do souboru bez třídy a bez metody `Main`:

```csharp
Console.WriteLine("Ahoj, světe");
```

Kompilátor si třídu a metodu `Main` vytvoří sám a v takovém programu můžeme používat i proměnnou `args`. Tuto formu generuje šablona Console App a budeme ji používat ve většině ukázek. Je vhodné vědět, že top-level statements může obsahovat pouze jeden soubor v projektu. Kód se souběžně může kombinovat s deklaracemi tříd, které zapíšeme pod příkazy.

{% hint style="info" %}
`using System;` jsme v krátké ukázce nepotřebovali. Šablona nových projektů totiž zapíná *implicit usings*, které automaticky doplní běžné jmenné prostory. Nastavení najdeme v souboru `.csproj`, viz rozšiřující část předchozí kapitoly.
{% endhint %}

## Identifikátory a klíčová slova

**Identifikátor** je název, který programátor dává proměnné, metodě, třídě nebo jiné entitě. Smí obsahovat písmena, číslice a podtržítko, nesmí začínat číslicí a nesmí být shodný s klíčovým slovem. Rozlišuje se velikost písmen, takže `vek` a `Vek` jsou dva různé identifikátory. Povoleny jsou i znaky s diakritikou, ale doporučujeme se jim vyhnout.

**Klíčová slova** (*keywords*) mají pro jazyk zvláštní význam, například `class`, `int`, `if`, `for`, `return` nebo `static`. Jejich seznam je pevný a ve vývojovém prostředí se zobrazují barevně. Pokud bychom chtěli klíčové slovo použít jako identifikátor, můžeme před ně napsat znak `@` (`@class`), což však zpravidla nepotřebujeme.

## Proměnné a konstanty, rozsah platnosti proměnných

### Proměnné

**Proměnná** je pojmenované místo v paměti, které uchovává hodnotu určitého typu. Deklarujeme ji zapsáním typu a názvu a hodnotu jí můžeme přiřadit hned nebo později:

```csharp
int vek = 20;
string jmeno = "Tomáš";
double vyska;
vyska = 1.82;
Console.WriteLine($"{jmeno} je starý {vek} let.");   // Tomáš je starý 20 let.
```

Typ `int` je celé číslo, `string` text a `double` číslo s desetinnou čárkou. V ukázce jsme použili **interpolovaný řetězec** `$"..."`, ve kterém se výrazy ve složených závorkách nahradí svými hodnotami. C# nedovolí použít proměnnou, které nebyla přiřazena hodnota, a ohlásí chybu kompilace. Datovým typům se budeme podrobně věnovat v následující kapitole. Typ lze také nechat určit kompilátorem pomocí klíčového slova `var`, ke kterému se vrátíme později.

### Konstanty

**Konstanta** je hodnota, která se po vytvoření nesmí změnit. Deklarujeme ji klíčovým slovem `const` a musí dostat hodnotu již při deklaraci:

```csharp
const double Pi = 3.14159;
// Pi = 3;   // chyba kompilace, konstantu nelze změnit
```

Konstanty používáme pro hodnoty, které se v programu nemění, a text se tím stává čitelnějším než použití „magických čísel“.

### Rozsah platnosti

**Rozsah platnosti** (*scope*) proměnné určuje, kde ji lze použít. Proměnná platí od místa deklarace do konce bloku `{ }`, ve kterém byla deklarována. Mimo blok neexistuje.

```csharp
int a = 1;
if (a > 0)
{
    int b = 2;
    Console.WriteLine(a + b);   // 3
}
// Console.WriteLine(b);   // chyba kompilace, b mimo blok neexistuje
```

Proměnná `a` je dostupná i uvnitř podřízeného bloku, zatímco proměnná `b` zanikne na konci bloku `if`. V C# navíc nelze v podřízeném bloku znovu deklarovat proměnnou se stejným názvem jako ve vnějším bloku, což je rozdíl proti některým jiným jazykům.

## Základní operátory

**Operátory** provádějí operace nad hodnotami. **Aritmetické operátory** jsou `+`, `-`, `*`, `/` a `%` (zbytek po dělení), pro zvýšení nebo snížení o jedničku slouží `++` a `--`. Dělení dvou celých čísel je celočíselné: `7 / 2` je `3`, nikoli `3.5`. **Relační operátory** porovnávají hodnoty a vrací `bool` (`true` nebo `false`): `==`, `!=`, `<`, `>`, `<=`, `>=`. **Logické operátory** `&&` (a zároveň), `||` (nebo) a `!` (negace) kombinují logické hodnoty. Operátory `&&` a `||` vyhodnocují zkráceně, tedy pravý operand se nevyhodnotí, pokud je výsledek jasný již z levého.

```csharp
int a = 7;
int b = 2;
Console.WriteLine(a / b);                  // 3
Console.WriteLine(a % b);                  // 1
Console.WriteLine((double)a / b);          // 3,5
Console.WriteLine(a > b && b > 0);         // True
```

Ukázka ukazuje celočíselné dělení, zbytek po dělení, dělení s přetypováním jednoho operandu na `double` a logickou kombinaci dvou porovnání. Výpis desetinného čísla závisí na nastavení kultury počítače, proto se může zobrazit čárka (`3,5`) nebo tečka (`3.5`). Přiřazení lze zkrátit například zápisem `a += 3`, který znamená `a = a + 3`.

## Podmíněné příkazy

**Podmíněný příkaz** provede kód jen tehdy, když je splněna podmínka. Základem je příkaz `if` s volitelnými větvemi `else if` a `else`. Podmínka musí být typu `bool`; na rozdíl od jazyka C nelze použít číslo.

```csharp
int body = 72;

if (body >= 90)
{
    Console.WriteLine("Výborně");
}
else if (body >= 50)
{
    Console.WriteLine("Prospěl");
}
else
{
    Console.WriteLine("Neprospěl");
}
```

Program postupně vyhodnocuje podmínky a provede první větev, jejíž podmínka platí. Pro hodnotu 72 vypíše `Prospěl`. Pro výběr z více konkrétních hodnot slouží příkaz `switch`:

```csharp
int den = 3;

switch (den)
{
    case 1:
        Console.WriteLine("Pondělí");
        break;
    case 2:
        Console.WriteLine("Úterý");
        break;
    default:
        Console.WriteLine("Jiný den");
        break;
}
```

Každá větev `case` musí končit příkazem `break` (nebo jiným příkazem, který ji ukončí). Na rozdíl od Javy nebo C se nepropadává do další větve. Větev `default` se provede, pokud neplatí žádná z předchozích. Existuje i stručnější zápis, **switch expression**, který vrací hodnotu:

```csharp
string nazev = den switch
{
    1 => "Pondělí",
    2 => "Úterý",
    _ => "Jiný den"
};
Console.WriteLine(nazev);   // Úterý
```

Podtržítko `_` zde představuje „cokoli jiného“. Tento zápis je jen ukázkou; širší možnosti porovnávání podle vzorů probereme později.

{% hint style="info" %}
Existuje také **ternární operátor** `podmínka ? a : b`, který vybere jednu ze dvou hodnot, například `string text = vek >= 18 ? "dospělý" : "nezletilý";`. Hodí se pro velmi jednoduché podmínky.
{% endhint %}

## Cykly

**Cyklus** opakuje blok kódu. Cyklus `for` se používá, pokud předem známe počet opakování. V hlavičce zapíšeme inicializaci, podmínku a krok:

```csharp
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"Průchod {i}");
}
```

Cyklus vypíše tři řádky, `Průchod 1` až `Průchod 3`. Cyklus `while` opakuje blok, dokud platí podmínka, a podmínku testuje před každým průchodem. Cyklus `do-while` ji naopak testuje až po provedení bloku, takže tělo proběhne vždy alespoň jednou.

```csharp
int n = 10;
while (n > 0)
{
    n -= 4;
}
Console.WriteLine(n);   // -2

do
{
    n++;
} while (n < 0);
Console.WriteLine(n);   // 0
```

Cyklus `foreach` prochází prvky kolekce nebo pole, aniž bychom potřebovali index:

```csharp
string[] mesta = { "Ostrava", "Brno", "Praha" };
foreach (string mesto in mesta)
{
    Console.WriteLine(mesto);
}
```

Proměnná `mesto` postupně nabývá hodnoty každého prvku. Její hodnotu uvnitř cyklu nelze měnit. S poli a kolekcemi se podrobněji seznámíme později.

### Příkazy break a continue

Průběh cyklu lze řídit dvěma příkazy. **`break`** cyklus okamžitě ukončí a pokračuje se kódem za ním. **`continue`** přeskočí zbytek aktuálního průchodu a pokračuje dalším průchodem.

```csharp
for (int i = 1; i <= 10; i++)
{
    if (i % 2 == 0) continue;   // sudá čísla přeskočíme
    if (i > 7) break;           // cyklus ukončíme
    Console.WriteLine(i);       // 1, 3, 5, 7
}
```

Sudá čísla se přeskočí příkazem `continue` a při dosažení hodnoty 9 cyklus skončí příkazem `break`, proto se vypíše `1`, `3`, `5` a `7`.

## Základní vstup a výstup

Pro komunikaci s uživatelem v konzoli slouží třída `Console`. Metoda `Console.WriteLine` vypíše text a přejde na nový řádek, zatímco `Console.Write` zůstane na stejném řádku. Metoda `Console.ReadLine` počká, než uživatel napíše řádek a stiskne Enter, a vrátí jej jako text.

```csharp
Console.Write("Zadejte své jméno: ");
string? jmeno = Console.ReadLine();
Console.WriteLine($"Ahoj, {jmeno}!");
```

Program se zeptá na jméno, uloží zadaný text do proměnné a pozdraví. Návratový typ `string?` značí, že metoda může vrátit hodnotu `null`, pokud vstup skončil, což se vysvětlí v kapitole o referenčních typech. Metoda `ReadLine` vždy vrací text, proto pro číselný vstup musíme text převést, například pomocí `int.Parse`:

```csharp
Console.Write("Zadejte věk: ");
int vek = int.Parse(Console.ReadLine()!);
Console.WriteLine($"Za rok vám bude {vek + 1}.");
```

Pokud uživatel nezadá platné číslo, vyvolá `int.Parse` výjimku. Bezpečnější převod ukážeme v rozšiřující části kapitoly o datových typech.

## Jmenné prostory (namespace)

**Jmenný prostor** (*namespace*) je pojmenovaná skupina souvisejících typů, tedy tříd, struktur, výčtů, rozhraní a delegátů. Slouží ke dvěma účelům. Zaprvé typy **logicky třídí**: knihovna .NET obsahuje tisíce typů a bez členění by se v nich nešlo vyznat, proto jsou typy pro práci se soubory ve jmenném prostoru `System.IO`, kolekce v `System.Collections.Generic` a práce s textem v `System.Text`. Zadruhé zabraňují **kolizím jmen**: dvě různé knihovny mohou obsahovat třídu `Timer` a jmenný prostor určí, kterou z nich myslíme. Plný název typu se skládá z názvu jmenného prostoru a názvu typu, například `System.IO.File`. Jmenné prostory mohou být zanořené a části názvu se oddělují tečkou (`System.Text.Json`), přičemž tečka je jen součástí názvu, nikoli vztahem mezi prostory.

Používáme dva způsoby, jak typ ze jmenného prostoru použít. Buď napíšeme **plný název**, nebo uvedeme na začátku souboru direktivu `using`, po které můžeme psát jen krátký název typu.

```csharp
// bez using: plný název typu
string text1 = System.IO.File.ReadAllText("data.txt");
```

```csharp
// s using na začátku souboru: krátký název
using System.IO;

string text2 = File.ReadAllText("data.txt");
```

Direktivy `using` se píší na začátek souboru, před ostatní kód. Direktiva `using` nic nenačítá ani nekopíruje, pouze říká kompilátoru, ve kterých jmenných prostorech má hledat typy, které v kódu zapisujeme jen krátkým jménem. Projekt přitom musí mít k příslušné knihovně přístup, jinak typ nenajdeme ani s `using`. Základní knihovna .NET je dostupná vždy a díky **implicit usings** (viz předchozí kapitola) se nejběžnější jmenné prostory přidávají automaticky.

Vlastní kód také organizujeme do jmenných prostorů. Jmenný prostor deklarujeme klíčovým slovem `namespace`. Moderní zápis s **file-scoped** jmenným prostorem uvede název jedním řádkem se středníkem a platí pro celý soubor. Starší zápis používá složené závorky a prostor platí jen uvnitř nich.

```csharp
// moderní zápis: platí pro celý soubor
namespace MojeAplikace.Model;

class Student
{
    public string Jmeno { get; set; } = "";
}
```

```csharp
// starší zápis se složenými závorkami
namespace MojeAplikace.Model
{
    class Student
    {
        public string Jmeno { get; set; } = "";
    }
}
```

Typ `Student` má nyní plný název `MojeAplikace.Model.Student`. Z jiného souboru ho použijeme buď s plným názvem, nebo přidáním `using MojeAplikace.Model;`. Podle konvence odpovídá název jmenného prostoru struktuře složek projektu a začíná názvem projektu nebo firmy. Kód ve stejném jmenném prostoru vidí typy navzájem bez `using`.

Direktiva `using` má další dvě varianty, které se hodí při kolizích nebo pro zkrácení zápisu. **Alias** pojmenuje typ nebo jmenný prostor jiným jménem a **`using static`** zpřístupní statické členy třídy bez zadání jejího názvu.

```csharp
using Casovac = System.Timers.Timer;   // alias pro typ
using static System.Math;               // statické členy bez názvu třídy

var t = new Casovac(1000);
Console.WriteLine(Sqrt(16));            // 4, místo Math.Sqrt(16)
```

{% hint style="info" %}
Direktivy `using` můžeme zapsat jednou pro celý projekt jako **global using** (`global using System.Text;`), čímž se zbavíme opakování v každém souboru. K této možnosti a k dalším formám direktiv se vrátíme v kapitole o specifických konstrukcích jazyka C#. Podrobný popis najdete v [dokumentaci jmenných prostorů](https://learn.microsoft.com/cs-cz/dotnet/csharp/fundamentals/types/namespaces).
{% endhint %}

## Komentáře v C#

**Komentář** je text, který kompilátor ignoruje a který slouží lidem, kteří kód čtou. Jednořádkový komentář začíná `//` a pokračuje do konce řádku, víceřádkový je uzavřen mezi `/*` a `*/`. Komentujeme, **proč** kód něco dělá, ne **co** dělá; to by mělo být zřejmé z kódu samotného. Dobré názvy proměnných a metod jsou lepší než komentář.

```csharp
// Jednořádkový komentář
int pocet = 5;   // komentář za příkazem

/* Víceřádkový
   komentář */
```

### XML dokumentační komentáře

Pro popis tříd, metod a vlastností se používají **XML dokumentační komentáře**, které začínají třemi lomítky `///` a obsahují XML značky. Vývojové prostředí je zobrazuje jako nápovědu IntelliSense při použití dané metody a lze z nich vygenerovat dokumentaci.

```csharp
/// <summary>
/// Vypočítá obsah obdélníku.
/// </summary>
/// <param name="a">Délka první strany.</param>
/// <param name="b">Délka druhé strany.</param>
/// <returns>Obsah obdélníku.</returns>
static double ObsahObdelniku(double a, double b)
{
    return a * b;
}
```

Značka `summary` shrnuje účel, `param` popisuje parametr a `returns` návratovou hodnotu. Komentář stačí napsat tři lomítka nad metodu a prostředí šablonu automaticky doplní.

## Pravidla pojmenování identifikátorů a konvence C#

Kromě povinných pravidel existují **konvence** pojmenování, které dodržuje drtivá většina C# programátorů a které usnadňují čtení cizího kódu. Konvence **PascalCase** (každé slovo velkým písmenem, např. `ObsahObdelniku`) se používá pro názvy tříd, metod, vlastností, jmenných prostorů a konstant. Konvence **camelCase** (první slovo malým písmenem, další velkým, např. `pocetStudentu`) se používá pro lokální proměnné a parametry. Rozhraní začínají písmenem `I` (`IEnumerable`). Soukromá pole bývají psána s podtržítkem na začátku (`_pocet`). Názvy mají být výstižné a bez zkratek.

V příkladech v tomto kurzu používáme české identifikátory bez diakritiky (`pocet`, `vek`), aby byl kód srozumitelný, zatímco v praxi se běžně používá angličtina. Nastavení a kontrolu konvencí umí vývojové prostředí vynucovat pomocí souboru `.editorconfig`.

## Shrnutí

C# je moderní, staticky typovaný objektově orientovaný jazyk, který vznikl spolu s platformou .NET a vyvíjí se v pravidelných verzích. Syntaxe vychází z C: příkazy končí středníkem a bloky se uzavírají do složených závorek. Program se skládá z příkazů v metodách, tříd a jmenných prostorů a začíná metodou `Main`, kterou lze od C# 9 vynechat díky **top-level statements**. Identifikátory se řídí pravidly a nesmí kolidovat s klíčovými slovy. Proměnné deklarujeme s typem, konstanty klíčovým slovem `const` a jejich platnost je omezena blokem `{ }`. Pracujeme s operátory aritmetickými, relačními a logickými a podmíněné vykonání zajišťují příkazy `if`, `switch` a `switch` výrazy. Opakování zajišťují cykly `for`, `while`, `do-while` a `foreach`, které lze řídit příkazy `break` a `continue`. S uživatelem komunikujeme pomocí `Console.WriteLine`, `Console.Write` a `Console.ReadLine`. Kód vysvětlujeme komentáři `//` a `/* */` a dokumentujeme XML komentáři `///`. Dodržujeme konvence PascalCase pro typy a metody a camelCase pro proměnné.
