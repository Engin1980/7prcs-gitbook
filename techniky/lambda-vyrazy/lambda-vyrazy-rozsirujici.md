# Lambda výrazy - Extended

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na základní kapitolu o lambda výrazech a není nezbytným minimem. Podíváme se na rozdíl mezi výrazovými a příkazovými lambdami, na výslovné a odvozené typování parametrů a na úskalí zachytávání lokálních proměnných, tedy na jejich životnost a časté chyby. Ukázky předpokládají, že používáme implicitní `using` direktivy projektu (`System`, `System.Collections.Generic`, `System.Linq`).

## Expression lambdas a statement lambdas

V základní části jsme si ukázali, že tělem lambdy může být jediný výraz, nebo blok příkazů. První tvar se označuje jako **expression lambda**, druhý jako **statement lambda**. Rozdíl není jen v zápisu. Výrazovou lambdu lze převést na **strom výrazů** (*expression tree*, typ `Expression<Func<...>>`), který program dokáže za běhu prozkoumat. Právě na tom stojí například Entity Framework, který z lambdy `p => p.Price > 100` vyrobí SQL dotaz. Příkazovou lambdu na strom výrazů převést nelze, je jen delegátem.

```csharp
using System.Linq.Expressions;

// expression lambda jako delegát i jako strom výrazů
Func<int, bool> asDelegate = c => c > 10;
Expression<Func<int, bool>> asExpressionTree = c => c > 10;

Console.WriteLine(asDelegate(15));   // True
Console.WriteLine(asExpressionTree);         // c => (c > 10)

// statement lambda: více příkazů, jen jako delegát
Func<int, int> factorial = n =>
{
    int result = 1;
    for (int i = 2; i <= n; i++)
    {
        result *= i;
    }
    return result;
};

Console.WriteLine(factorial(5));      // 120
// Expression<Func<int, int>> chyba = n => { return n; };   // chyba kompilace
```

První lambda funguje ve dvou podobách. Jako delegát ji zavoláme, jako strom výrazů si ji můžeme prohlédnout nebo přeložit do jiného jazyka. Druhá lambda s blokem příkazů je jen delegát. V běžném programování stačí vědět, že v místech, kde API očekává `Expression<...>`, musíme psát lambdu s výrazovým tělem.

## Typované a implicitně typované parametry

Parametry lambdy mohou být **implicitně typované** (typ odvodí kompilátor) nebo **explicitně typované** (typ uvedeme). U jedné lambdy nelze oba způsoby míchat, buď typujeme všechny parametry, nebo žádný. Explicitní typy potřebujeme, když kompilátor nemá z čeho typ odvodit, například při použití `var`, nebo když chceme vyřešit nejednoznačnost při přetížení metod.

```csharp
// implicitní typy, odvozeno z Func<int, int, int>
Func<int, int, int> a = (x, y) => x + y;

// explicitní typy, nutné pro var
var b = (int x, int y) => x + y;

// modifikátory vyžadují explicitní typy
var increase = (ref int h) => h++;

int number = 5;
increase(ref number);
Console.WriteLine(number);   // 6

// výchozí hodnota parametru (C# 12) a nevyužité parametry
var greeting = (string name = "světe") => $"Ahoj, {name}!";
Console.WriteLine(greeting());          // Ahoj, světe!
Console.WriteLine(greeting("Petře"));   // Ahoj, Petře!

Func<int, int, int> firstOnly = (x, _) => x;   // druhý parametr ignorujeme
```

Lambda se `ref` nebo `out` parametrem vyžaduje explicitní typy, protože modifikátor je součástí podpisu. Od verze C# 12 mohou mít lambdy také výchozí hodnoty parametrů a parametry `params`, což je užitečné především u lokálních pomocných funkcí. Pro nevyužité parametry se používá podtržítko (*discard*). Pokud je jich víc, podtržítka lze zapsat `(_, _) => ...`.

{% hint style="info" %}
Lambdě lze přidat atributy a modifikátor `static` (`static x => x * 2`). Statická lambda nesmí zachytávat žádné lokální proměnné, a kompilátor tak ohlídá, že lambda nic neodkazuje z okolí. Podrobnosti jsou v [dokumentaci](https://learn.microsoft.com/cs-cz/dotnet/csharp/language-reference/operators/lambda-expressions).
{% endhint %}

## Zachytávání lokálních proměnných, jejich životnost a úskalí

Zachycená proměnná žije tak dlouho, dokud existuje delegát, který ji používá. Kompilátor ji za nás přesune ze zásobníku do skrytého objektu na haldě, takže přežije i návrat z metody. Tento mechanismus je pohodlný, ale má tři běžná úskalí.

Prvním je **zachycení proměnné cyklu `for`**. Cyklus má jedinou proměnnou `i`, kterou všechny lambdy sdílejí, a po jeho skončení proto všechny vidí konečnou hodnotu. U cyklu `foreach` se proměnná pro každý průchod vytváří znovu, takže se tam problém neprojeví.

```csharp
var action = new List<Action>();

for (int i = 0; i < 3; i++)
{
    action.Add(() => Console.Write(i + " "));
}
foreach (var a in action) a();     // 3 3 3
Console.WriteLine();

action.Clear();
for (int i = 0; i < 3; i++)
{
    int copy = i;               // nová proměnná pro každý průchod
    action.Add(() => Console.Write(copy + " "));
}
foreach (var a in action) a();     // 0 1 2
Console.WriteLine();

action.Clear();
foreach (var c in new[] { 10, 20, 30 })
{
    action.Add(() => Console.Write(c + " "));
}
foreach (var a in action) a();     // 10 20 30
```

V prvním cyklu všechny tři lambdy odkazují na tutéž proměnnou `i`, která po cyklu obsahuje hodnotu 3. Řešením je v těle cyklu vytvořit pomocnou proměnnou `copy`, která je pro každý průchod nová. Cyklus `foreach` se chová správně sám.

Druhým úskalím je **změna zachycené proměnné mimo lambdu**. Lambda nevidí hodnotu z okamžiku svého vzniku, ale hodnotu v okamžiku volání. Pokud potřebujeme „zmrazit“ hodnotu, musíme ji zkopírovat do nové proměnné, jak jsme viděli výše.

```csharp
int rate = 10;
Func<int, int> withVat = price => price + price * rate / 100;

Console.WriteLine(withVat(100));   // 110
rate = 20;
Console.WriteLine(withVat(100));   // 120, lambda vidí novou hodnotu
```

Třetím úskalím je **životnost objektů**. Pokud lambda zachytí objekt (nebo implicitně `this`), objekt zůstane v paměti, dokud žije delegát. Typickým příkladem je odběratel události: lambda, která zůstane přihlášená k dlouho žijícímu vydavateli, drží při životě i vše, co zachytila. Kód se pak chová jako únik paměti. U událostí se proto lambdy, které chceme později odhlásit, ukládají do proměnné, aby šly odebrat operátorem `-=`.

```csharp
Action? occurred = null;
Action handler = () => Console.WriteLine("Odběr");

occurred += handler;
occurred?.Invoke();    // Odběr

occurred -= handler;     // lambdu máme v proměnné, jde odhlásit
occurred?.Invoke();    // nic se nevypíše, delegát je prázdný
```

{% hint style="warning" %}
Lambdu zapsanou přímo v `+=` nelze později odebrat, protože při `-=` by se vytvořila nová, jiná instance. Pokud odběr chceme zrušit, uložíme lambdu do proměnné a tu použijeme na obou místech.
{% endhint %}

## Shrnutí

**Expression lambda** má jediný výraz a lze ji převést na strom výrazů (`Expression<...>`), **statement lambda** má blok příkazů a je jen delegátem. Parametry lambdy mohou být implicitně nebo explicitně typované, ale nelze je v rámci jedné lambdy míchat. Explicitní typy potřebujeme u `var`, modifikátorů `ref` a `out` a u výchozích hodnot parametrů. Nepoužité parametry označujeme podtržítkem a lambdu lze označit `static`, aby nic nezachytávala. Zachycené proměnné žijí, dokud žije delegát, a lambda vidí jejich aktuální hodnotu. Úskalím je sdílená proměnná cyklu `for`, kterou řešíme kopií do nové proměnné, změna zachycené hodnoty po vytvoření lambdy a prodloužení životnosti zachycených objektů, zejména u událostí.
