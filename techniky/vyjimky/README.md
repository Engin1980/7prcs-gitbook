# Výjimky

Program se při běhu může dostat do situace, kterou autor nepředpokládal: soubor neexistuje, uživatel zadá text místo čísla, síť se přeruší nebo dojde k dělení nulou. **Výjimky** (_exceptions_) jsou mechanismus, který takové chyby oznámí a umožní na ně reagovat, aniž by bylo nutné po každém volání kontrolovat návratový kód. Princip znáte z Javy, a proto se zde soustředíme na to, jak se výjimky zapisují a zpracovávají v C# a v čem se od jiných jazyků liší. V kapitole si vysvětlíme zpracování výjimek, hierarchii typů výjimek, bloky `try`, `catch` a `finally`, vyvolání výjimky pomocí `throw` a vytvoření vlastní výjimky. Také odlišíme výjimku za běhu od chyby kompilace.

## Výjimky a princip jejich zpracování

**Výjimka** je objekt, který popisuje chybu nebo mimořádnou situaci. Když k ní dojde, běžný tok programu se přeruší a výjimka se začne **šířit** zásobníkem volání nahoru, tedy z metody, ve které vznikla, do metody, která ji zavolala, a tak dále, dokud ji někdo nezpracuje. Pokud ji nezachytí žádná metoda, program skončí s chybovým hlášením.

```mermaid
flowchart LR
    A["Main"] --> B["ZpracujSoubor"] --> C["PrectiRadek"]
    C -->|"vznikne výjimka"| D["Není zachycena v PrectiRadek"]
    D -->|"šíří se výše"| E["Není zachycena v ZpracujSoubor"]
    E -->|"šíří se výše"| F["Zachycena v Main (catch)"]
```

Díky tomu nemusí každá metoda sama chyby ošetřovat. Může je nechat vyřešit tam, kde se ví, jak na ně reagovat.

{% hint style="warning" %}
Rozdíl proti Javě: C# nemá **kontrolované výjimky**. Metoda nemusí v hlavičce deklarovat (`throws`), jaké výjimky může vyvolat, a kompilátor nevynucuje jejich zpracování. Odpovědnost za ošetření je tak na programátorovi.
{% endhint %}

## Základní typy výjimek a jejich hierarchie

Všechny výjimky jsou objekty tříd odvozených od základní třídy **`System.Exception`**. Z ní dědí třída `SystemException` pro výjimky vyvolané běhovým prostředím a řada dalších konkrétních typů. Nejčastěji se setkáte s těmito:

```mermaid
flowchart TB
    E["Exception"] --> SE["SystemException"]
    E --> AE["ApplicationException (nepoužívat)"]
    SE --> ARG["ArgumentException"]
    ARG --> ARN["ArgumentNullException"]
    ARG --> AOR["ArgumentOutOfRangeException"]
    SE --> IOE["InvalidOperationException"]
    SE --> FE["FormatException"]
    SE --> NRE["NullReferenceException"]
    SE --> DZE["DivideByZeroException"]
    SE --> IOX["IOException"]
    IOX --> FNF["FileNotFoundException"]
```

Typ `ArgumentException` a jeho potomci označují neplatný argument metody, `InvalidOperationException` volání, které není v aktuálním stavu objektu možné, `FormatException` text v nesprávném formátu (například při `int.Parse`), `DivideByZeroException` celočíselné dělení nulou a `IOException` chybu při vstupu a výstupu, jejímž potomkem je například `FileNotFoundException`. Důležitá vlastnost hierarchie je, že kdo zachytí obecný typ, zachytí i všechny typy z něj odvozené.

## Bloky try, catch a finally

Kód, který může vyvolat výjimku, umístíme do bloku **`try`**. Pokud se výjimka vyskytne, provede se odpovídající blok **`catch`**. Blok **`finally`** se provede vždy, ať výjimka nastala, nebo ne, a slouží k uvolnění prostředků.

```csharp
try
{
    Console.Write("Zadejte číslo: ");
    int number = int.Parse(Console.ReadLine()!);
    Console.WriteLine(100 / number);
}
catch (FormatException)
{
    Console.WriteLine("Nezadali jste číslo.");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Nulou nelze dělit.");
}
finally
{
    Console.WriteLine("Konec zpracování.");
}
```

Při zadání textu `abc` vznikne `FormatException` a vypíše se příslušná zpráva, při zadání `0` vznikne `DivideByZeroException`. Ve všech případech se po skončení vypíše „Konec zpracování“. Větví `catch` může být více a kontrolují se **v pořadí zápisu**. Specifičtější typy proto píšeme před obecnějšími, jinak by obecnější větev zachytila vše a kompilátor by ohlásil chybu.

{% hint style="info" %}
Dříve se bloky `finally` používaly primárně k uvolňování prostředků. Dnes se však uvolňování v C# řeší pomocí klíčového slova `using` - viz napřílkad [#spravne-uvolnovani-prostredku-pomoci-using](../../datove-typy/prace-se-soubory/#spravne-uvolnovani-prostredku-pomoci-using "mention"). S blokem `finally` se proto dnes setkáte už jen výjimečně.
{% endhint %}

Pokud potřebujeme zjistit podrobnosti, deklarujeme v `catch` proměnnou výjimky:

```csharp
try
{
    File.ReadAllText("neexistuje.txt");
}
catch (FileNotFoundException ex)
{
    Console.WriteLine(ex.Message);      // popis chyby
    Console.WriteLine(ex.FileName);     // název hledaného souboru
}
```

Základní vlastnosti každé výjimky jsou `Message` (popis), `StackTrace` (zásobník volání v době vzniku) a `InnerException` (příčina, viz rozšiřující část).

## Zpracování výjimek

Je třeba rozhodnout, **kdy** výjimku zachytit. Zachytit ji má smysl tehdy, když umíme na chybu smysluplně reagovat - obecně jsou dvě možnosti:

* umíme chybu napravit a pokračovat v běhu programu (dosazením výchozí hodnoty,  požádat uživatele o opravu vstupu, použít náhradní hodnotu nebo zapsat chybu do logu);
* potřebujeme/chceme k chybě doplnit rozšiřující informaci a pak ji nechat propagovat dále.&#x20;

Pokud neumíme nic rozumného udělat, necháme výjimku šířit dál.&#x20;

{% hint style="danger" %}
Neděláme tzv. „polykání“ výjimek, tedy prázdný blok `catch`, který chybu skryje a program pokračuje v nesprávném stavu.
{% endhint %}

```csharp
// špatně: chyba zmizí beze stopy
try { Process(); }
catch (Exception) { }

// lépe: zachytíme konkrétní chybu a reagujeme na ni
try { Process(); }
catch (IOException ex)
{
    Log.WriteError($"Chyba při práci se souborem: {ex.Message}");
}
```

Očekávané situace, jako je neplatný vstup, je lepší ošetřit podmínkou nebo metodou `TryParse` než výjimkou, protože výjimky jsou výrazně pomalejší než běžné podmínky.

## Vyvolání výjimky pomocí throw

Výjimku vyvoláme sami příkazem **`throw`**, kterému předáme nově vytvořený objekt výjimky. Používáme ho, když metoda zjistí, že nemůže splnit svůj úkol, například dostala neplatný argument.

```csharp
static double SquareRoot(double x)
{
    if (x < 0)
        throw new ArgumentOutOfRangeException(nameof(x), "Hodnota nesmí být záporná.");

    return Math.Sqrt(x);
}

try
{
    SquareRoot(-4);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(ex.Message);
}
```

Vybíráme výstižný typ výjimky a do zprávy píšeme, co je špatně. Pro kontrolu hodnoty `null` existuje pomocná metoda `ArgumentNullException.ThrowIfNull(parametr)`.

{% hint style="info" %}
Výraz `nameof(x)` předá název parametru a vyhne se tak zapsání textu, který by se mohl rozejít při přejmenování.&#x20;
{% endhint %}

## Vytvoření vlastní výjimky

Pokud žádná vestavěná výjimka nevystihuje chybovou situaci v naší aplikaci, vytvoříme vlastní třídu odvozenou od `Exception` (nebo od jiné vhodné výjimky). Jejím názvem je podle konvence slovo končící na `Exception`.

```csharp
class InsufficientFundsException : Exception
{
    public decimal Missing { get; }

    public InsufficientFundsException(decimal missing)
        : base($"Na účtu chybí {missing} Kč.")
    {
        Missing = missing;
    }
}

class Account
{
    public decimal Balance { get; private set; } = 500;

    public void Withdraw(decimal amount)
    {
        if (amount > Balance)
            throw new InsufficientFundsException(amount - Balance);
        Balance -= amount;
    }
}

try
{
    new Account().Withdraw(800);
}
catch (InsufficientFundsException ex)
{
    Console.WriteLine(ex.Message);   // Na účtu chybí 300 Kč.
}
```

Naše výjimka nese navíc informaci o chybějící částce a volající ji může využít. Zprávu předáváme konstruktoru předka pomocí `: base(...)`, jak jsme se učili v kapitole o dědičnosti.

## Výjimky při běhu aplikace

Výjimky mohou vznikat na mnoha místech: při práci se soubory, sítí, databází, převodu typů nebo při přístupu mimo hranice pole (`IndexOutOfRangeException`). Pokud výjimka nikde nebyla zachycena, program ukončí a vypíše typ výjimky, zprávu a zásobník volání. Ten je užitečný při hledání chyby, protože ukazuje, kde chyba vznikla.

```
Unhandled exception. System.DivideByZeroException: Attempted to divide by zero.
   at Program.<Main>$(String[] args) in C:\Projekt\Program.cs:line 5
```

Hláška ukazuje typ výjimky, text a zásobník volání s číslem řádku. Při vývoji nás Visual Studio na místo výjimky samo přesměruje.

## Rozdíl mezi chybou kompilace a výjimkou za běhu

**Chyba kompilace** vzniká při překladu: kód porušuje pravidla jazyka (chybí středník, nesouhlasí typ) a program se nepodaří přeložit, takže jej nelze ani spustit. **Výjimka** vzniká až za běhu, kdy je program již spuštěn a dostane se do situace, kterou nelze zpracovat, například při dělení nulou. Chyby kompilace opravujeme úpravou kódu, výjimky navíc **ošetřujeme** v programu, protože mohou záviset na vstupu nebo okolnostech, které při psaní kódu neznáme.

```csharp
int a = "text";        // chyba kompilace, nelze přeložit

int b = 0;
int c = 10 / b;        // přeloží se, ale za běhu vyvolá DivideByZeroException
```

## Shrnutí

**Výjimka** je objekt popisující chybu, který se šíří zásobníkem volání, dokud není zachycen. C# na rozdíl od Javy nemá kontrolované výjimky. Všechny výjimky dědí od třídy `Exception` a tvoří hierarchii, například `ArgumentException`, `FormatException` nebo `IOException`. Zpracování se zapisuje bloky **`try`**, **`catch`** a **`finally`**, přičemž specifičtější `catch` píšeme před obecnějšími. Zachycujeme jen to, na co umíme reagovat, a chyby nikdy nepolykáme. Vlastní výjimku vyvoláme příkazem **`throw`** a nově ji můžeme definovat jako třídu odvozenou od `Exception`. Výjimka za běhu se liší od chyby kompilace, která se zjistí při překladu. Další témata, jako vnořené bloky, filtry `when`, `InnerException`, zachování zásobníku, best practices nebo výjimky v asynchronním kódu, najdete v [rozšiřující části](vyjimky-rozsireni.md).
