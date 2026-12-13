# Delegáti a události

Někdy potřebujeme předat do metody jako parametr nikoli data, ale **chování**: „až skončíš, zavolej tuhle funkci“, „seřaď prvky podle tohoto pravidla“ nebo „dej vědět, když uživatel klikne na tlačítko“. V jazyce Java se to řeší rozhraními a anonymními třídami, v C# k tomu slouží **delegáti**. Na nich staví **události**, mechanismus, kterým objekt oznamuje ostatním, že se něco stalo. Událostmi pracují například tlačítka ve WinForms, WPF a Blazoru. V kapitole si vysvětlíme, co je delegát, jak se deklaruje, vytváří a volá, jak se předávají metody jako parametry a jak funguje multicast. Seznámíme se s vestavěnými delegáty `Action`, `Func` a `Predicate<T>`, s deklarací, vyvoláním a odběrem událostí a s typy `EventHandler` a `EventHandler<TEventArgs>`. Nakonec objasníme vztah mezi delegátem a událostí.

## Delegát (delegate)

**Delegát** je typ, který představuje **odkaz na metodu** určitého tvaru, tedy s danými parametry a návratovým typem. Proměnná typu delegát pak může uchovávat jakoukoli metodu odpovídající tomuto tvaru, předávat se jako parametr a později se zavolat. Obdobou v jiných jazycích jsou ukazatele na funkce nebo funkcionální rozhraní. Delegát je typově bezpečný: kompilátor ohlídá, že přiřazená metoda má správnou signaturu - tedy že sedí datové typy a počet parametrů a také že odpovídá návratový typ.

### Deklarace delegáta

Delegát deklarujeme klíčovým slovem `delegate` a zapisujeme jako hlavičku metody bez těla. Určuje parametry a návratový typ metod, které lze přiřadit.

```csharp
delegate int Operation(int a, int b);
```

Delegát `Operation` představuje libovolnou metodu, která přijímá dva `int` a vrací `int`. Samotná deklarace je pouze popis typu, ještě na žádnou metodu neukazuje.

### Vytvoření instance delegáta

Instanci delegáta získáme přiřazením názvu metody se shodným podpisem.

```csharp
static int AddUp(int a, int b) => a + b;
static int Multiply(int a, int b) => a * b;

Operation op = AddUp;          // delegát ukazuje na metodu AddUp
op = Multiply;                // přesměrujeme na jinou metodu
```

Proměnná `op` nyní může odkazovat na kteroukoli z obou metod, protože mají shodný podpis. Metoda s jiným podpisem by způsobila chybu kompilace.

{% hint style="info" %}
Zápis `Operation op = new Operation(AddUp)` je také možný, ale stručnější je přímé přiřazení.
{% endhint %}

### Volání delegáta

Delegáta voláme jako běžnou metodu, případně zápisem `op.Invoke(...)`. Pokud může být `null`, je bezpečné použít `op?.Invoke(...)`.

```csharp
Operation op = AddUp;
int x = op(3, 4);     // 7
int y = op.Invoke(3, 4); // 7

op = Multiply;
x = op(3, 4); // 12
y = op.Invoke(3, 4);  // 12
```

Stejný řádek `op(3, 4)` tedy provede podle aktuálního obsahu proměnné různé výpočty. V tom spočívá užitečnost delegátů.

### Předávání metod jako parametrů

Delegát lze použít jako parametr metody. Metoda tak dostane chování od volajícího a nemusí vědět, co přesně se provede. Typickým příkladem je metoda, která na každý prvek pole použije zadanou operaci.

```csharp
static void ApplyToAll(int[] numbers, Func<int, int> operation)
{
    foreach (int c in numbers)
    {
        Console.WriteLine(operation(c));
    }
}

static int Square(int x) => x * x;

ApplyToAll(new[] { 1, 2, 3 }, Square);          // 1, 4, 9
ApplyToAll(new[] { 1, 2, 3 }, x => x + 100);     // 101, 102, 103
```

Druhé volání používá **lambda výraz** `x => x + 100`, tedy funkci bez názvu zapsanou přímo v místě použití. Lambdy jsou v praxi nejběžnější způsob, jak delegáta vytvořit.

### Multicast delegáti

Delegát může odkazovat na **více metod současně**. Přidáváme je operátorem `+=` a odebíráme operátorem `-=`. Při volání se provedou postupně v pořadí přidání. Takovému delegátu se říká **multicast**. Pokud má návratovou hodnotu, vrátí se hodnota poslední metody.

```csharp
Action notification = null!;
notification += () => Console.WriteLine("První");
notification += () => Console.WriteLine("Druhý");
notification += () => Console.WriteLine("Třetí");

notification();   // První, Druhý, Třetí
```

Jedno volání provede všechny tři akce. Tento mechanismus využívají události: jeden zdroj upozorní libovolný počet odběratelů.

### Vestavěné delegáty Action a Func

Knihovna .NET obsahuje generické delegáty pro většinu případů, takže vlastní deklarace většinou nepotřebujeme. **`Action`** představuje metodu **bez návratové hodnoty** (`void`) s až šestnácti parametry (`Action<int, string>`). **`Func`** představuje metodu **s návratovou hodnotou**, přičemž poslední typový parametr je návratový typ (`Func<int, int, int>` přijímá dva `int` a vrací `int`).

```csharp
Action<string> print = text => Console.WriteLine(text);
print("Ahoj");

Func<int, int, int> sum = (a, b) => a + b;
Console.WriteLine(sum(2, 3));   // 5

Func<double> random = () => Random.Shared.NextDouble();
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
Action<string, int> repeat = (text, times) =>
{
    for (int i = 0; i < times; i++) Console.Write(text);
    Console.WriteLine();
};
repeat("ab", 3);                                  // ababab

Func<string, int, bool> isLonger = (text, length) => text.Length > length;
Console.WriteLine(isLonger("Praha", 3));           // True

Func<int, int> absolute = Math.Abs;         // lze přiřadit i pojmenovanou metodu
```

Poslední řádek ukazuje, že `Action` a `Func` nejsou omezeny na lambdy: přiřadit lze libovolnou metodu s odpovídajícím podpisem. Výhodou těchto delegátů je, že nemusíme deklarovat vlastní typ `delegate` pro každý podpis. Vlastní delegát volíme hlavně tehdy, když chceme typu dát výstižný název nebo používáme parametry `ref` či `out`.

### Predikát Predicate\<T>

**`Predicate<T>`** je delegát, který přijímá jeden parametr a vrací `bool`. Určuje, zda hodnota splňuje podmínku. Používají jej například metody `List<T>.Find` nebo `RemoveAll`.

```csharp
Predicate<int> isEven = c => c % 2 == 0;
Console.WriteLine(isEven(4));   // True

var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
numbers.RemoveAll(isEven);
Console.WriteLine(string.Join(",", numbers));   // 1,3,5
```

Funkčně je ekvivalentní `Func<T, bool>`, ale má svůj vlastní název, a proto jej vidíme především ve starších rozhraních API.

## Události (events)

**Událost** (_event_) je mechanismus, kterým objekt, **vydavatel** (_publisher_), oznamuje ostatním objektům, **odběratelům** (_subscribers_), že se něco stalo. Vydavatel neví, kdo jeho události odebírá a kolik jich je, jen oznámení vyvolá. Odběratelé se přihlásí a v reakci se zavolá jejich metoda. Je to implementace návrhového vzoru _Observer_. Klasickým příkladem je kliknutí na tlačítko: tlačítko nezná, co má aplikace dělat, jen vyvolá událost `Click`.

```mermaid
sequenceDiagram
    participant V as Publisher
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
class Thermometer
{
    public event Action<double>? TemperatureChanged;

    private double temperature;

    public double Temperature
    {
        get => temperature;
        set
        {
            temperature = value;
            if (TemperatureChanged != null)        // vyvolání události
                TemperatureChanged(temperature);
            
            TemperatureChanged?.Invoke(temperature);   // rychlejší vyvolání události
        }
    }
}
```

Událost je typu `Action<double>`, takže odběratelé dostanou novou teplotu, která se posílá jako parametr. Otazník označuje, že událost může být `null`, pokud ji nikdo neodebírá.

### Vyvolání události

Událost vyvolá pouze třída, ve které je deklarována. Zápis `TemperatureChanged?.Invoke(...)` ji zavolá, jen pokud má alespoň jednoho odběratele. Bez kontroly by volání události bez odběratelů skončilo `NullReferenceException`. Vně třídy událost vyvolat nelze, což ji odlišuje od běžného delegáta.

### Přihlášení a odhlášení odběratele události

Odběratel se přihlásí operátorem `+=` a odhlásí operátorem `-=`. Kód odběratele může být pojmenovaná metoda, nebo lambda.

```csharp
var thermometer = new Thermometer();

void React(double t) => Console.WriteLine($"Teplota je {t} °C");

thermometer.TemperatureChanged += React;
thermometer.TemperatureChanged += t =>
{
    if (t > 30) Console.WriteLine("Pozor, horko!");
};

thermometer.Temperature = 25;   // Teplota je 25 °C
thermometer.Temperature = 35;   // Teplota je 35 °C, Pozor, horko!

thermometer.TemperatureChanged -= React;
thermometer.Temperature = 20;   // reaguje už jen druhý odběratel
```

Odhlásit lze jen pojmenovanou metodu, nikoli lambdu zapsanou přímo, protože by nešlo určit, která instance se má odebrat. Zapomenuté odhlášení může způsobit, že vydavatel udržuje při životě objekty, které už nepotřebujeme. Více v rozšiřující části.

### EventHandler a EventHandler\<TEventArgs>

Pro události existuje ustálená konvence. Delegát **`EventHandler`** má dva parametry: `object? sender` (kdo událost vyvolal) a `EventArgs e` (data události). Varianta **`EventHandler<TEventArgs>`** nese vlastní typ dat. Knihovní třídy, WinForms i WPF tuto konvenci dodržují, proto ji dodržujeme i my.

```csharp
class TemperatureEventArgs : EventArgs
{
    public double Temperature { get; }
    public TemperatureEventArgs(double temperature) => Temperature = temperature;
}

class Thermometer2
{
    public event EventHandler<TemperatureEventArgs>? TemperatureChanged;

    public void Measure(double value)
    {
        TemperatureChanged?.Invoke(this, new TemperatureEventArgs(value));
    }
}

var t = new Thermometer2();
t.TemperatureChanged += (sender, e) => Console.WriteLine($"Nově {e.Temperature} °C");
t.Measure(22.5);   // Nově 22,5 °C
```

Vydavatel předává sebe sama jako `sender` a data jako objekt odvozený od `EventArgs`. Odběratel tak může zjistit, který objekt událost vyvolal, a využít další informace o ní. Název události bývá v minulém čase (`TemperatureChanged`, `Clicked`), vyvolávající metodu často pojmenováváme `OnTemperatureChanged`.

### Vztah mezi delegátem a událostí

Událost je v podstatě **delegát s omezeným přístupem**. Veřejný delegát by mohl kdokoli zvenčí zavolat, přepsat přiřazením `=` a tím odstranit ostatní odběratele. Událost vnější kód dovoluje pouze přihlásit (`+=`) a odhlásit (`-=`), zatímco volání a nulování jsou vyhrazeny vlastní třídě. Událost tak chrání vydavatele před zásahy zvenčí.

```csharp
class Publisher
{
    public Action? Callback;          // zvenčí lze zavolat i přepsat
    public event Action? Occurred;    // zvenčí jen +=, -=
}

var v = new Publisher();
v.Callback = () => { };               // přepíše všechny odběratele
v.Callback?.Invoke();                 // zvenčí možné
v.Occurred += () => { };              // povoleno
// v.Occurred = () => { };            // chyba kompilace
// v.Occurred?.Invoke();              // chyba kompilace
```

## Shrnutí

**Delegát** je typ odkazu na metodu s pevným podpisem. Deklarujeme jej klíčovým slovem `delegate`, přiřazením metody vytvoříme instanci a voláme jej jako funkci. Delegáty umožňují předávat chování do jiných metod a pomocí `+=` a `-=` vytvářet **multicast** delegáty. Vestavěné typy **`Action`** (bez návratové hodnoty), **`Func`** (s návratovou hodnotou) a **`Predicate<T>`** (vrací `bool`) vlastní deklarace většinou nahradí. **Událost** deklarovaná klíčovým slovem `event` umožňuje vydavateli oznamovat změny odběratelům, kteří se přihlašují a odhlašují operátory `+=` a `-=`, a vyvolat ji může jen vlastní třída. Podle konvence používáme `EventHandler` a `EventHandler<TEventArgs>` s parametry `sender` a `e`. Událost je delegát s omezeným přístupem. Další témata, jako anonymní metody, **closures**, vlastní typy argumentů, bezpečné vyvolávání, správu životního cyklu odběratelů a slabé události, najdete v [delegati-a-udalosti-rozsireni.md](delegati-a-udalosti-rozsireni.md "mention").
