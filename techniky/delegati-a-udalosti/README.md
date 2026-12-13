# Delegáti a události

Někdy potřebujeme předat do metody jako parametr nikoli data, ale **chování**: „až skončíš, zavolej tuhle funkci“, „seřaď prvky podle tohoto pravidla“ nebo „dej vědět, když uživatel klikne na tlačítko“. V jazyce Java se to řeší rozhraními a anonymními třídami, v C# k tomu slouží **delegáti**. Na nich staví **události**, mechanismus, kterým objekt oznamuje ostatním, že se něco stalo. Událostmi pracují například tlačítka ve WinForms, WPF a Blazoru. V kapitole si vysvětlíme, co je delegát, jak se deklaruje, vytváří a volá, jak se předávají metody jako parametry a jak funguje multicast. Seznámíme se s vestavěnými delegáty `Action`, `Func` a `Predicate<T>`, s deklarací, vyvoláním a odběrem událostí a s typy `EventHandler` a `EventHandler<TEventArgs>`. Nakonec objasníme vztah mezi delegátem a událostí.

## Delegát (delegate)

**Delegát** je typ, který představuje **odkaz na metodu** určitého tvaru, tedy s danými parametry a návratovým typem. Proměnná typu delegát pak může uchovávat jakoukoli metodu odpovídající tomuto tvaru, předávat se jako parametr a později se zavolat. Obdobou v jiných jazycích jsou ukazatele na funkce nebo funkcionální rozhraní. Delegát je typově bezpečný: kompilátor ohlídá, že přiřazená metoda má správnou signaturu - tedy že sedí datové typy a počet parametrů a také že odpovídá návratový typ.

### Deklarace delegáta

Delegát deklarujeme klíčovým slovem `delegate` a zapisujeme jako hlavičku metody bez těla. Určuje parametry a návratový typ metod, které lze přiřadit.

```csharp
delegate int Operace(int a, int b);
```

Delegát `Operace` představuje libovolnou metodu, která přijímá dva `int` a vrací `int`. Samotná deklarace je pouze popis typu, ještě na žádnou metodu neukazuje.

### Vytvoření instance delegáta

Instanci delegáta získáme přiřazením názvu metody se shodným podpisem.

```csharp
static int Secti(int a, int b) => a + b;
static int Vynasob(int a, int b) => a * b;

Operace op = Secti;          // delegát ukazuje na metodu Secti
op = Vynasob;                // přesměrujeme na jinou metodu
```

Proměnná `op` nyní může odkazovat na kteroukoli z obou metod, protože mají shodný podpis. Metoda s jiným podpisem by způsobila chybu kompilace.

{% hint style="info" %}
Zápis `Operace op = new Operace(Secti)` je také možný, ale stručnější je přímé přiřazení.
{% endhint %}

### Volání delegáta

Delegáta voláme jako běžnou metodu, případně zápisem `op.Invoke(...)`. Pokud může být `null`, je bezpečné použít `op?.Invoke(...)`.

```csharp
Operace op = Secti;
int x = op(3, 4);     // 7
int y = op.Invoke(3, 4); // 7

op = Vynasob;
x = op(3, 4); // 12
y = op.Invoke(3, 4);  // 12
```

Stejný řádek `op(3, 4)` tedy provede podle aktuálního obsahu proměnné různé výpočty. V tom spočívá užitečnost delegátů.

### Předávání metod jako parametrů

Delegát lze použít jako parametr metody. Metoda tak dostane chování od volajícího a nemusí vědět, co přesně se provede. Typickým příkladem je metoda, která na každý prvek pole použije zadanou operaci.

```csharp
static void ProvedNaVsech(int[] cisla, Func<int, int> operace)
{
    foreach (int c in cisla)
    {
        Console.WriteLine(operace(c));
    }
}

static int Ctverec(int x) => x * x;

ProvedNaVsech(new[] { 1, 2, 3 }, Ctverec);          // 1, 4, 9
ProvedNaVsech(new[] { 1, 2, 3 }, x => x + 100);     // 101, 102, 103
```

Druhé volání používá **lambda výraz** `x => x + 100`, tedy funkci bez názvu zapsanou přímo v místě použití. Lambdy jsou v praxi nejběžnější způsob, jak delegáta vytvořit.

### Multicast delegáti

Delegát může odkazovat na **více metod současně**. Přidáváme je operátorem `+=` a odebíráme operátorem `-=`. Při volání se provedou postupně v pořadí přidání. Takovému delegátu se říká **multicast**. Pokud má návratovou hodnotu, vrátí se hodnota poslední metody.

```csharp
Action oznameni = null!;
oznameni += () => Console.WriteLine("První");
oznameni += () => Console.WriteLine("Druhý");
oznameni += () => Console.WriteLine("Třetí");

oznameni();   // První, Druhý, Třetí
```

Jedno volání provede všechny tři akce. Tento mechanismus využívají události: jeden zdroj upozorní libovolný počet odběratelů.

### Vestavěné delegáty Action a Func

Knihovna .NET obsahuje generické delegáty pro většinu případů, takže vlastní deklarace většinou nepotřebujeme. **`Action`** představuje metodu **bez návratové hodnoty** (`void`) s až šestnácti parametry (`Action<int, string>`). **`Func`** představuje metodu **s návratovou hodnotou**, přičemž poslední typový parametr je návratový typ (`Func<int, int, int>` přijímá dva `int` a vrací `int`).

```csharp
Action<string> vypis = text => Console.WriteLine(text);
vypis("Ahoj");

Func<int, int, int> soucet = (a, b) => a + b;
Console.WriteLine(soucet(2, 3));   // 5

Func<double> nahodne = () => Random.Shared.NextDouble();
```

Delegáty `Action` a `Func` využívá například LINQ: parametr metody `Where` je ve skutečnosti `Func<T, bool>`.

Oba delegáty existují v mnoha **variantách** podle počtu parametrů. Typové parametry vždy uvádějí typy vstupů a u `Func` na posledním místě navíc typ výsledku. Následující tabulka ukazuje nejčastější tvary.

| Delegát                 | Parametry      | Návratová hodnota | Odpovídá metodě         |
| ----------------------- | -------------- | ----------------- | ----------------------- |
| `Action`                | žádné          | žádná (`void`)    | `void M()`              |
| `Action<T>`             | jeden typu `T` | žádná             | `void M(T a)`           |
| `Action<T1, T2>`        | dva            | žádná             | `void M(T1 a, T2 b)`    |
| `Func<TResult>`         | žádné          | typu `TResult`    | `TResult M()`           |
| `Func<T, TResult>`      | jeden typu `T` | typu `TResult`    | `TResult M(T a)`        |
| `Func<T1, T2, TResult>` | dva            | typu `TResult`    | `TResult M(T1 a, T2 b)` |

Obě skupiny podporují až šestnáct vstupních parametrů. U `Func` je návratový typ vždy poslední typový parametr: `Func<int, string, bool>` představuje metodu s parametry `int` a `string`, která vrací `bool`. Pokud tedy metoda nic nevrací, použijeme `Action`, pokud vrací hodnotu, `Func`. Delegát `Func<T, bool>` je často používaný tvar **predikátu**, zatímco `Func<T, TVysledek>` slouží jako **selector**, tedy funkce vybírající nebo přepočítávající hodnotu.

```csharp
Action<string, int> opakuj = (text, kolikrat) =>
{
    for (int i = 0; i < kolikrat; i++) Console.Write(text);
    Console.WriteLine();
};
opakuj("ab", 3);                                  // ababab

Func<string, int, bool> jeDelsi = (text, delka) => text.Length > delka;
Console.WriteLine(jeDelsi("Praha", 3));           // True

Func<int, int> absolutni = Math.Abs;         // lze přiřadit i pojmenovanou metodu
```

Poslední řádek ukazuje, že `Action` a `Func` nejsou omezeny na lambdy: přiřadit lze libovolnou metodu s odpovídajícím podpisem. Výhodou těchto delegátů je, že nemusíme deklarovat vlastní typ `delegate` pro každý podpis. Vlastní delegát volíme hlavně tehdy, když chceme typu dát výstižný název nebo používáme parametry `ref` či `out`.

### Predikát Predicate\<T>

**`Predicate<T>`** je delegát, který přijímá jeden parametr a vrací `bool`. Určuje, zda hodnota splňuje podmínku. Používají jej například metody `List<T>.Find` nebo `RemoveAll`.

```csharp
Predicate<int> jeSude = c => c % 2 == 0;
Console.WriteLine(jeSude(4));   // True

var cisla = new List<int> { 1, 2, 3, 4, 5, 6 };
cisla.RemoveAll(jeSude);
Console.WriteLine(string.Join(",", cisla));   // 1,3,5
```

Funkčně je ekvivalentní `Func<T, bool>`, ale má svůj vlastní název, a proto jej vidíme především ve starších rozhraních API.

## Události (events)

**Událost** (_event_) je mechanismus, kterým objekt, **vydavatel** (_publisher_), oznamuje ostatním objektům, **odběratelům** (_subscribers_), že se něco stalo. Vydavatel neví, kdo jeho události odebírá a kolik jich je, jen oznámení vyvolá. Odběratelé se přihlásí a v reakci se zavolá jejich metoda. Je to implementace návrhového vzoru _Observer_. Klasickým příkladem je kliknutí na tlačítko: tlačítko nezná, co má aplikace dělat, jen vyvolá událost `Click`.

```mermaid
sequenceDiagram
    participant V as Vydavatel
    participant A as Odběratel A
    participant B as Odběratel B
    A->>V: přihlášení (+=)
    B->>V: přihlášení (+=)
    V->>A: vyvolání události
    V->>B: vyvolání události
```

### Deklarace události

Událost deklarujeme v třídě vydavatele klíčovým slovem `event` a typem delegáta, který určuje podpis zpracovávajících metod.

```csharp
class Teplomer
{
    public event Action<double>? TeplotaZmenena;

    private double teplota;

    public double Teplota
    {
        get => teplota;
        set
        {
            teplota = value;
            if (TeplotaZmenena != null)        // vyvolání události
                TeplotaZmenena(teplota);
            
            TeplotaZmenena?.Invoke(teplota);   // rychlejší vyvolání události
        }
    }
}
```

Událost je typu `Action<double>`, takže odběratelé dostanou novou teplotu, která se posílá jako parametr. Otazník označuje, že událost může být `null`, pokud ji nikdo neodebírá.

### Vyvolání události

Událost vyvolá pouze třída, ve které je deklarována. Zápis `TeplotaZmenena?.Invoke(...)` ji zavolá, jen pokud má alespoň jednoho odběratele. Bez kontroly by volání události bez odběratelů skončilo `NullReferenceException`. Vně třídy událost vyvolat nelze, což ji odlišuje od běžného delegáta.

### Přihlášení a odhlášení odběratele události

Odběratel se přihlásí operátorem `+=` a odhlásí operátorem `-=`. Kód odběratele může být pojmenovaná metoda, nebo lambda.

```csharp
var teplomer = new Teplomer();

void Reaguj(double t) => Console.WriteLine($"Teplota je {t} °C");

teplomer.TeplotaZmenena += Reaguj;
teplomer.TeplotaZmenena += t =>
{
    if (t > 30) Console.WriteLine("Pozor, horko!");
};

teplomer.Teplota = 25;   // Teplota je 25 °C
teplomer.Teplota = 35;   // Teplota je 35 °C, Pozor, horko!

teplomer.TeplotaZmenena -= Reaguj;
teplomer.Teplota = 20;   // reaguje už jen druhý odběratel
```

Odhlásit lze jen pojmenovanou metodu, nikoli lambdu zapsanou přímo, protože by nešlo určit, která instance se má odebrat. Zapomenuté odhlášení může způsobit, že vydavatel udržuje při životě objekty, které už nepotřebujeme. Více v rozšiřující části.

### EventHandler a EventHandler\<TEventArgs>

Pro události existuje ustálená konvence. Delegát **`EventHandler`** má dva parametry: `object? sender` (kdo událost vyvolal) a `EventArgs e` (data události). Varianta **`EventHandler<TEventArgs>`** nese vlastní typ dat. Knihovní třídy, WinForms i WPF tuto konvenci dodržují, proto ji dodržujeme i my.

```csharp
class TeplotaEventArgs : EventArgs
{
    public double Teplota { get; }
    public TeplotaEventArgs(double teplota) => Teplota = teplota;
}

class Teplomer2
{
    public event EventHandler<TeplotaEventArgs>? TeplotaZmenena;

    public void Zmer(double hodnota)
    {
        TeplotaZmenena?.Invoke(this, new TeplotaEventArgs(hodnota));
    }
}

var t = new Teplomer2();
t.TeplotaZmenena += (sender, e) => Console.WriteLine($"Nově {e.Teplota} °C");
t.Zmer(22.5);   // Nově 22,5 °C
```

Vydavatel předává sebe sama jako `sender` a data jako objekt odvozený od `EventArgs`. Odběratel tak může zjistit, který objekt událost vyvolal, a využít další informace o ní. Název události bývá v minulém čase (`TeplotaZmenena`, `Clicked`), vyvolávající metodu často pojmenováváme `OnTeplotaZmenena`.

### Vztah mezi delegátem a událostí

Událost je v podstatě **delegát s omezeným přístupem**. Veřejný delegát by mohl kdokoli zvenčí zavolat, přepsat přiřazením `=` a tím odstranit ostatní odběratele. Událost vnější kód dovoluje pouze přihlásit (`+=`) a odhlásit (`-=`), zatímco volání a nulování jsou vyhrazeny vlastní třídě. Událost tak chrání vydavatele před zásahy zvenčí.

```csharp
class Vydavatel
{
    public Action? Delegat;          // zvenčí lze zavolat i přepsat
    public event Action? Udalost;    // zvenčí jen +=, -=
}

var v = new Vydavatel();
v.Delegat = () => { };               // přepíše všechny odběratele
v.Delegat?.Invoke();                 // zvenčí možné
v.Udalost += () => { };              // povoleno
// v.Udalost = () => { };            // chyba kompilace
// v.Udalost?.Invoke();              // chyba kompilace
```

## Shrnutí

**Delegát** je typ odkazu na metodu s pevným podpisem. Deklarujeme jej klíčovým slovem `delegate`, přiřazením metody vytvoříme instanci a voláme jej jako funkci. Delegáty umožňují předávat chování do jiných metod a pomocí `+=` a `-=` vytvářet **multicast** delegáty. Vestavěné typy **`Action`** (bez návratové hodnoty), **`Func`** (s návratovou hodnotou) a **`Predicate<T>`** (vrací `bool`) vlastní deklarace většinou nahradí. **Událost** deklarovaná klíčovým slovem `event` umožňuje vydavateli oznamovat změny odběratelům, kteří se přihlašují a odhlašují operátory `+=` a `-=`, a vyvolat ji může jen vlastní třída. Podle konvence používáme `EventHandler` a `EventHandler<TEventArgs>` s parametry `sender` a `e`. Událost je delegát s omezeným přístupem. Další témata, jako anonymní metody, **closures**, vlastní typy argumentů, bezpečné vyvolávání, správu životního cyklu odběratelů a slabé události, najdete v [delegati-a-udalosti-rozsireni.md](delegati-a-udalosti-rozsireni.md "mention").
