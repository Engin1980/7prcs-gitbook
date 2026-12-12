# Lambda výrazy

Jakmile potřebujeme předat jen drobnou operaci, například „vynásob číslo dvěma“ nebo „vyber sudá čísla“, je nepohodlné pro každou z nich psát samostatnou pojmenovanou metodu. Právě tento problém řeší **lambda výrazy** (_lambda expressions_): umožňují zapsat funkci bez názvu přímo v místě, kde ji potřebujeme. V této kapitole si ukážeme jejich syntaxi se zápisem parametrů a těla, jednoduché i vícepříkazové lambdy a lambdy s různým počtem parametrů. Vysvětlíme si, jak kompilátor odvozuje typy a návratovou hodnotu, jak lambdy předáváme metodám a čím se liší od pojmenovaných metod. Podíváme se také na zachytávání proměnných z okolního kódu a na čtyři základní tvary lambd, které potkáme v knihovně .NET na každém kroku: predikát, selector, `Func` a `Action`.

## Syntaxe lambda výrazů

Lambda výraz je zkrácený zápis anonymní funkce. Skládá se ze tří částí: seznamu parametrů, operátoru `=>` (token, čteme jej „jde do“, anglicky _goes to_) a těla. Vlevo od šipky jsou vstupy, vpravo výsledek nebo kód, který se má provést. Zápis `x => x * 2` tedy čteme „x jde do x krát dva“ a vyjadřuje funkci, která vrátí dvojnásobek svého vstupu.

```csharp
Func<int, int> zdvojnasob = x => x * 2;

int výsledek = zdvojnasob(5);   // 10
```

Proměnná `zdvojnasob` má typ `Func<int, int>`, tedy funkce přijímající `int` a vracející `int`. Lambda se do ní uloží stejně jako jakákoli jiná hodnota a poté ji voláme jako běžnou metodu.&#x20;

{% hint style="info" %}
Pro datový typ proměnné, do kterého dáváme jak hodnotu funkci, používáme typ `Func`, který má dva generické parametry:

1. typ (nebo více typů oddělených čárkou), který je vstupem
2. posledním parametrem je typ, který funkce vrací.

Dále v textu se budeme těmto typům - delegátům - věnovat později - [delegati-a-udalosti](../delegati-a-udalosti/ "mention"). Zatím stačí vědět, že funkce `Func<int, int, double>` je funkce, kterám jako vstupy 2 hodnoty `int` a jako výstup hodnotu typu `double`.

Pokud potřebujeme metodu, která nic nevrací, tak použijeme typ `Action<xxx>`, kde místo `xxx` opět píšeme datové typy, které jsou vstupem do této metody. Návratovým typem je `void`.
{% endhint %}

Schéma ukazuje, ze kterých částí se lambda skládá.

```mermaid
flowchart LR
    A["Parametry<br/>(a, b)"] --> B["Operátor<br/>=>"] --> C["Tělo<br/>a + b"]
```

Je-li parametr jediný, můžeme vynechat závorky: `x => x * 2`. Pro nula nebo více než jeden parametr jsou závorky povinné: `() => 5`, `(a, b) => a + b`. Typy parametrů obvykle nepíšeme, kompilátor je odvodí z typu delegáta, do kterého lambdu ukládáme. Můžeme je však uvést i výslovně, například `(int a, int b) => a + b`, což využijeme v následujících oddílech.

{% hint style="info" %}
Šipka `=>` se používá i u členů s výrazovým tělem (`public int Dvakrat() => 2 * hodnota;`). Význam je příbuzný, ale nejde o lambdu: tam šipka jen zkracuje zápis těla metody. Členům s výrazovým tělem se věnuje kapitola [Specifické konstrukce C#](../specificke-konstrukce-c/).
{% endhint %}

## Jednoduché a vícepříkazové lambda výrazy

Podle těla rozlišujeme dva tvary. Pokud je tělem jediný výraz, zapíšeme jej přímo za šipku a jeho hodnota je výsledkem lambdy. Takové lambdě říkáme **lambda s výrazovým tělem** (_expression lambda_). Potřebujeme-li provést více příkazů, tělo uzavřeme do složených závorek a výsledek případně vrátíme příkazem `return`, jako v běžné metodě. Takové lambdě říkáme **lambda s tělem příkazů** (_statement lambda_).

```csharp
Func<int, int> druhaMocnina = c => c * c;

Func<int, string> popis = c =>
{
    if (c < 0)
    {
        return "záporné";
    }

    return c % 2 == 0 ? "sudé" : "liché";
};

Console.WriteLine(druhaMocnina(7));   // 49
Console.WriteLine(popis(-3));         // záporné
Console.WriteLine(popis(8));          // sudé
```

První lambda je jednoduchý výpočet na jednom řádku. Druhá potřebuje větvení, a proto má tělo ve složených závorkách a vrací hodnotu pomocí `return`. Pravidlo je prosté: kdykoli se tělo vejde do jednoho výrazu, použijeme kratší zápis, jinak sáhneme po závorkách. Pokud je lambda delší než několik řádků, je to znamení, že by pro přehlednost měla být raději pojmenovanou metodou.

## Lambda výrazy bez parametrů, s jedním nebo více parametry

Počet parametrů lambdy určuje typ delegáta, do kterého ji uložíme. Lambda bez parametrů se zapisuje prázdnými závorkami před šipkou.

```csharp
Action pozdrav = () => Console.WriteLine("Dobrý den");
Func<int, int> dvakrat = x => x * 2;
Func<int, int, int> soucet = (a, b) => a + b;
Func<double, double, double, double> prumer = (a, b, c) => (a + b + c) / 3;

pozdrav();                                   // Dobrý den
Console.WriteLine(dvakrat(4));               // 8
Console.WriteLine(soucet(2, 3));             // 5
Console.WriteLine(prumer(1.0, 2.0, 6.0));    // 3
```

Všimněte si, že počet parametrů v lambdě musí odpovídat delegátu. Typ `Func<int, int, int>` očekává dva parametry typu `int` a vrací `int`, takže `(a, b) => a + b` sedí, zatímco `x => x` by nevyhovovalo. Parametr, který v těle nepotřebujeme, můžeme pojmenovat podtržítkem: `(_, _) => 0` přijímá dva parametry, ale ignoruje je. Využijeme to například u událostí, jejichž odběratel nepotřebuje `sender` ani `e`.

## Návratové hodnoty a odvození typů

Návratový typ lambdy nezapisujeme, kompilátor jej odvodí z těla. Pokud je tělem výraz, je návratovým typem typ tohoto výrazu. U lambdy s tělem příkazů je to typ vracených hodnot. Lambda, která nic nevrací, odpovídá delegátu `Action`; lambda s hodnotou delegátu `Func`.

```csharp
// typ delegáta zadáme my, lambda se mu přizpůsobí
Func<int, double> polovina = c => c / 2.0;

// od C# 10 si typ odvodí kompilátor sám, pokud uvedeme typy parametrů
var obsah = (double a, double b) => a * b;      // Func<double, double, double>
var vypis = (string zprava) => Console.WriteLine(zprava);   // Action<string>

Console.WriteLine(polovina(7));    // 3,5
Console.WriteLine(obsah(3, 4));    // 12
vypis("Hotovo");                   // Hotovo

// var chyba = x => x * 2;         // chyba kompilace, typ x nelze odvodit
```

V prvním případě typ zadáváme my a kompilátor z něj odvodí typy parametrů i výsledku. Ve druhém případě použijeme `var`, a kompilátor tak musí typ delegáta určit podle samotné lambdy. To je možné jen tehdy, když jsou všechny parametry typované: bez nich by nevěděl, jak má `x` vypadat. Takto odvozenému typu se říká **přirozený typ** lambdy (_natural type_). Používejte jej pro krátké místní lambdy; u veřejných rozhraní je čitelnější uvést typ delegáta výslovně.

{% hint style="info" %}
Návratový typ lze u lambdy uvést i výslovně, před seznam parametrů: `var cislo = int (string s) => s.Length;`. Potřebujeme jej jen výjimečně, například pokud lambda vrací různé typy a chceme vybrat společný. Podrobněji je zápis popsán v [dokumentaci k lambda výrazům](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/lambda-expressions).
{% endhint %}

## Předávání lambda výrazů jako parametrů metod

Největší užitek mají lambdy ve chvíli, kdy je předáváme jiné metodě, aby je použila. Metoda tak dostane chování jako parametr a může jej provést, kdy potřebuje. Tento princip stojí za téměř celým rozhraním LINQ a za metodami kolekcí, jako jsou `List<T>.FindAll`, `Sort` nebo `ForEach`.

```csharp
var teploty = new List<double> { 21.5, 18.0, 25.3, 30.1, 12.7 };

// parametr metody FindAll je delegát Predicate<double>, což je vlastně Func<double, bool>
var tepla = teploty.FindAll(t => t > 20);
Console.WriteLine(string.Join(", ", tepla));   // 21,5, 25,3, 30,1

// vlastní metoda, která přijímá lambdu
static void Opakuj(int pocet, Action akce)
{
    for (int i = 0; i < pocet; i++)
    {
        akce();
    }
}

Opakuj(3, () => Console.WriteLine("Ahoj"));
```

Metoda `FindAll` dostane podmínku jako lambdu a zavolá ji pro každý prvek. Její autor nemusí vědět, co přesně hledáme, a uživatel zase nemusí psát vlastní cyklus. Druhá ukázka ukazuje, že vlastní metoda, která přijímá `Action` nebo `Func`, funguje stejně. Metoda `Opakuj` neví, co se bude opakovat, a kód se vloží až při volání. Chování tak oddělujeme od postupu, který jej používá.

## Rozdíl mezi lambda výrazy a pojmenovanými metodami

Lambda a pojmenovaná metoda spolu úzce souvisí. Obě se dají zavolat. Rozdíl je především v tom, co potřebujeme. Pojmenovanou metodu zvolíme, když má logika smysluplný název, používá se na více místech, je delší nebo ji chceme samostatně testovat. Lambdu zvolíme pro krátkou jednorázovou operaci, která má smysl jen v místě použití, a navíc potřebuje přístup k lokálním proměnným okolního kódu (viz další oddíl).

```csharp
// pojmenovaná (lokální) funkce
static bool JeSude(int cislo) => cislo % 2 == 0;

var cisla = new List<int> { 1, 2, 3, 4, 5, 6 };

var a = cisla.FindAll(JeSude);              // předání metody pojmenované
var b = cisla.FindAll(c => c % 2 == 0);     // totéž pomocí lambdy

Console.WriteLine(string.Join(",", a));     // 2,4,6
Console.WriteLine(string.Join(",", b));     // 2,4,6
```

Obě volání dají stejný výsledek. Pojmenovaná varianta má výhodu v tom, že název `JeSude` vypovídá o záměru, a lze ji znovu použít. Lambda je kratší a je vidět přímo u volání. Kompilátor lambdu přeloží na skrytou metodu, takže po stránce výkonu se obě varianty prakticky neliší. Lambdu však nemůžeme volat jinak než přes proměnnou nebo parametr, v němž je uložena, a těžko ji lze testovat samostatně.

{% hint style="info" %}
Praktické pravidlo: když si u lambdy nejste jisti, co dělá, nebo ji potřebujete na více místech, přesuňte ji do pojmenované metody. Dobrý název je často lepší dokumentace než komentář.
{% endhint %}

## Zachytávání proměnných z okolního kontextu (closures)

Lambda může používat nejen své parametry, ale také lokální proměnné metody, ve které vznikla. Říkáme, že je **zachytí** a lambda spolu se zachycenými proměnnými tvoří tzv. **uzávěr** (_closure_). Tuto vlastnost už jsme krátce viděli v kapitole o delegátech; nyní si ji ukážeme podrobněji. Důležité je, že lambda nedostane kopii hodnoty, ale přístup k samotné proměnné.

```csharp
int prah = 20;
var teploty = new List<double> { 21.5, 18.0, 25.3, 30.1, 12.7 };

var nad = teploty.FindAll(t => t > prah);
Console.WriteLine(nad.Count);   // 3

prah = 25;                      // změníme zachycenou proměnnou
nad = teploty.FindAll(t => t > prah);
Console.WriteLine(nad.Count);   // 2

// počítadlo, které si pamatuje stav mezi voláními
static Func<int> VytvorPocitadlo()
{
    int hodnota = 0;
    return () => ++hodnota;
}

var prvni = VytvorPocitadlo();
var druhe = VytvorPocitadlo();

Console.WriteLine(prvni());   // 1
Console.WriteLine(prvni());   // 2
Console.WriteLine(druhe());   // 1, každé počítadlo má vlastní proměnnou
```

V první části lambda používá proměnnou `prah` z okolí, takže ji nemusíme předávat jako parametr. Druhá ukázka je zajímavější: proměnná `hodnota` by po skončení metody `VytvorPocitadlo` normálně zanikla, ale protože ji vrácená lambda zachytila, zůstává naživu, dokud existuje samotná lambda. Každé volání `VytvorPocitadlo` vytvoří novou proměnnou, a proto jsou obě počítadla nezávislá. Na zachycených proměnných se také projevují některé záludnosti, kterým se věnuje [rozšiřující část](lambda-vyrazy-rozsirujici.md).

{% hint style="warning" %}
Zachycená proměnná se čte až ve chvíli, kdy se lambda zavolá, nikoli když vznikla. Pokud se její hodnota mezitím změní, lambda uvidí hodnotu novou.
{% endhint %}

## Základní typy lambda výrazů

V praxi se pořád opakují čtyři tvary lambd, které je užitečné umět pojmenovat.&#x20;

* **Predikát** (_predicate_) je lambda tvaru `x => bool`: přijme hodnotu a rozhodne, zda splňuje podmínku. Používá se při filtrování, například v metodách `Where`, `FindAll`, `Any` nebo `RemoveAll`.&#x20;
* **Selector** je lambda tvaru `x => y`, která z hodnoty vytvoří jinou, třeba její vlastnost nebo přepočet. Používá jej metoda `Select`, při řazení pak `OrderBy`.&#x20;

Obecné delegáty **`Func`** (vrací hodnotu) a **`Action`** (nevrací nic) pak pokryjí všechno ostatní, jak jsme je vidět v kapitole o delegátech [delegati-a-udalosti](../delegati-a-udalosti/ "mention").

| Tvar                 | Typ delegáta                        | Typické použití            |
| -------------------- | ----------------------------------- | -------------------------- |
| Predikát `x => bool` | `Func<T, bool>` nebo `Predicate<T>` | `Where`, `Any`, `FindAll`  |
| Selector `x => y`    | `Func<T, TVysledek>`                | `Select`, `OrderBy`        |
| Funkce               | `Func<...>`                         | výpočty s výsledkem        |
| Akce                 | `Action<...>`                       | `ForEach`, vedlejší efekty |

```csharp
var ceny = new List<decimal> { 120m, 45m, 300m, 80m, 15m };

// predikát: které ceny jsou vyšší než 50?
var drahe = ceny.Where(c => c > 50);

// selector: přepočet na ceny s DPH
var sDph = ceny.Select(c => c * 1.21m);

// Func: vlastní výpočet slevy
Func<decimal, decimal, decimal> sleva = (cena, procenta) => cena * (100 - procenta) / 100;

// Action: výpis každé ceny
ceny.ForEach(c => Console.WriteLine($"Cena: {c} Kč"));

Console.WriteLine(string.Join(", ", drahe));                        // 120, 300, 80
Console.WriteLine(string.Join(", ", sDph.Select(c => c.ToString("0.00"))));   // 145,20, 54,45, 363,00, 96,80, 18,15
Console.WriteLine(sleva(200m, 15m));                                // 170
```

Ukázka shrnuje vše, co jsme se naučili. Predikát `c => c > 50` vybere prvky, selector `c => c * 1.21m` je přepočítá, `Func` s dvěma parametry vypočítá slevu a `Action` v metodě `ForEach` každou cenu vypíše. Ve všech případech lambda zastupuje drobné pravidlo, které si volaná metoda sama nedokáže vymyslet. K rozhraní LINQ se podrobněji vrátíme v kapitole [Kolekce a LINQ](../../datove-typy/kolekce/).

TODO: obrázek – Prompt: "Clean educational infographic, flat vector style, light background: a list of numbers going through a funnel labelled 'Predikát x => x > 50', then through a box labelled 'Selector x => x \* 1.21', result list on the right; Czech labels 'Vstup', 'Filtrování', 'Přepočet', 'Výstup'."

## Samostatné cvičení

Vytvořte seznam `produkty` s deseti položkami, kde každá je dvojice názvu (`string`) a ceny (`decimal`), například jako n-tice `(string Nazev, decimal Cena)`. Hodnoty si vymyslete sami, ať jsou mezi nimi levné i drahé produkty. Na tomto seznamu postupně vyřešte následující úkoly.

1. Vytvořte proměnnou typu `Func<decimal, decimal>`, do které uložíte lambdu přidávající k ceně DPH 21 %, a vypište výsledek pro několik cen.
2. Pomocí lambdy vyberte z `produkty` všechny položky dražší než 100 Kč a vypište jejich názvy. Použijte metodu `Where` a poté `Select`.
3. Napište vlastní metodu `Zpracuj(List<decimal> ceny, Func<decimal, decimal> uprava)`, která vrátí nový seznam s upravenými cenami. Zavolejte ji dvakrát s různými lambdami (například sleva 10 % a zaokrouhlení na celé koruny).
4. Vytvořte proměnnou `limit` a lambdu, která vybere produkty levnější než `limit`. Změňte hodnotu `limit` a lambdu zavolejte znovu. Ověřte, že se výsledek změnil, a vysvětlete proč.
5. Napište metodu, která vrací `Func<int>` a při každém zavolání vrátí o 10 více než při předchozím volání (prvně 10, pak 20, 30…). Vytvořte dvě takové funkce a ověřte, že na sobě nezávisí.
6. Vypište produkty seřazené podle ceny sestupně pomocí `OrderByDescending` a selectoru, a každý z nich vypište pomocí `ForEach` s lambdou typu `Action`.

## Shrnutí

**Lambda výraz** zapisujeme ve tvaru `parametry => tělo` a vytváří anonymní funkci, kterou ukládáme do delegáta. Má-li tělo jediný výraz, jde o lambdu s výrazovým tělem; potřebujeme-li více příkazů, použijeme složené závorky a `return`. Počet parametrů se zapisuje prázdnými závorkami, jedním parametrem bez závorek, nebo seznamem v závorkách, a musí odpovídat delegátu. Typy parametrů a návratovou hodnotu kompilátor odvodí z delegáta, případně z přirozeného typu při použití `var` s typovanými parametry. Lambdy předáváme jako parametry metod, například `FindAll` nebo vlastní metodě s parametrem `Action` či `Func`, a oddělujeme tak chování od postupu. Oproti pojmenovaným metodám jsou kratší a vznikají přímo v místě použití; delší nebo opakovaně používanou logiku je lepší vyčlenit do pojmenované metody. Lambda může zachytit lokální proměnné okolního kódu (**closure**) a vidí jejich aktuální hodnotu. Nejčastějšími tvary jsou **predikát** (`x => bool`), **selector** (`x => y`), `Func` a `Action`. Další podrobnosti, například rozdíl mezi výrazovými a příkazovými lambdami, explicitní typování parametrů a úskalí zachytávání proměnných, najdete v [rozšiřující části](lambda-vyrazy-rozsirujici.md).
