# Asynchronní programování

Představme si aplikaci, která po kliknutí stáhne data z internetu. Pokud program po dobu stahování jen čeká, okno zamrzne a uživatel si myslí, že aplikace přestala fungovat. Server, který pro každý požadavek zablokuje jedno vlákno čekáním na databázi, zase brzy narazí na limit počtu vláken. Řešením je **asynchronní programování**: místo čekání se vlákno uvolní pro jinou práci a program pokračuje, až když je výsledek k dispozici. V C# je tento model podpořen klíčovými slovy `async` a `await` a typy `Task` a `Task<T>`, které činí asynchronní kód téměř stejně čitelným jako běžný. V kapitole si vysvětlíme rozdíl mezi synchronním a asynchronním během, blokujícími a neblokujícími operacemi a princip, na kterém model stojí. Ukážeme `async` a `await`, návratové typy, spuštění a čekání na asynchronní operaci, souběžné čekání na více úloh, rušení pomocí `CancellationToken`, zpracování výjimek a zásady pro návrh asynchronních metod.

## Synchronní a asynchronní programování

**Synchronní** kód provádí příkazy jeden po druhém a každý musí skončit, než začne další. Pokud některý trvá dlouho, celý program čeká. **Asynchronní** kód umožňuje dlouho trvající operaci zahájit a mezitím dělat něco jiného. Až je operace hotová, program se vrátí k jejímu výsledku. Asynchronní neznamená nutně „na jiném vlákně“. Důležité je, že program na výsledek nečeká zbytečně.

```mermaid
flowchart LR
    subgraph S["Synchronní"]
        direction LR
        S1["Příkaz 1"] --> S2["Čekání na síť"] --> S3["Příkaz 3"]
    end
    subgraph A["Asynchronní"]
        direction LR
        A1["Příkaz 1"] --> A2["Zahájení operace"] --> A3["Jiná práce"] --> A4["Pokračování s výsledkem"]
    end
```

Jak se při čekání vlákno věnuje jiné práci a pak se vrací, ukazuje časová osa komunikace mezi vláknem a operačním systémem.

```mermaid
sequenceDiagram
    participant V as Vlákno programu
    participant OS as Operační systém (síť, disk)
    V->>OS: Zahájení operace (await)
    Note over V: Vlákno se uvolní
    V->>V: Jiná práce (obsluha okna, další požadavek)
    OS-->>V: Operace hotová
    Note over V: Naplánuje se pokračování za await
    V->>V: Pokračování s výsledkem
```

V tomto schématu vlákno po zahájení operace nečeká. Může obsloužit jiné události nebo požadavky a po dokončení operace se vrátí a pokračuje příkazem za `await`.

## Blokující a neblokující operace

**Blokující** operace je operace, která zastaví vlákno, které ji volá, dokud neskončí. Typickým příkladem je `Thread.Sleep(5000)`, kdy vlákno nedělá nic. Pokud k tomu dojde na vlákně, které obsluhuje uživatelské rozhraní, okno přestane reagovat. **Neblokující** operace vlákno uvolní, takže může dělat jinou práci, a po dokončení operace se naplánuje pokračování. Rozdíl ukazuje srovnání `Thread.Sleep` a `await Task.Delay`.

```csharp
Thread.Sleep(2000);          // vlákno stojí 2 sekundy
await Task.Delay(2000);      // vlákno se uvolní, kód pokračuje za 2 sekundy
```

{% hint style="info" %}
Volání klasických metod, například `person.calculateSalary()` je v základu blokujícím voláním, není-li realizováno pomocí asynchronního mechanismu - viz níže.
{% endhint %}

## Princip asynchronního programování v .NET

Asynchronní práce se v .NET opírá o dvě myšlenky. Operace, které čekají na vnější zdroj (síť, disk, databáze), nepotřebují při čekání žádné vlákno, protože čeká operační systém a pošle upozornění, až je hotovo.

Samotný program pracuje s objektem **`Task`**, který představuje **slib výsledku v budoucnosti**: úloha, která už třeba běží, ještě neskončila, nebo už skončila a nese výsledek či chybu.

Kompilátor přepíše metodu s `await` na stavový automat, který se po dokončení úlohy znovu spustí tam, kde skončil. Díky tomu můžeme psát asynchronní kód lineárně.

{% hint style="info" %}
Model `async`/`await` není jediný způsob, jak s asynchronní prací zacházet. Starší kód v C# používal **zpětná volání** (_callbacks_), kdy se pokračování předávalo jako lambda a několik kroků za sebou se zanořovalo. Jiné jazyky používají **sliby** (`Promise` v JavaScriptu) nebo **reaktivní proudy** (knihovna RxJS, v .NET _Reactive Extensions_), kde se zpracování zapisuje jako řetěz operátorů. Stejný úkol, stažení dat a jejich zpracování, může v RxJS vypadat takto:

```javascript
from(fetch(adresa))
  .pipe(
    switchMap(odpoved => odpoved.text()),
    map(text => text.length)
  )
  .subscribe(delka => console.log(delka));
```

V C# stejnou myšlenku zapíšeme lineárně: `string text = await klient.GetStringAsync(adresa); int delka = text.Length;`. Reaktivní styl se vyplatí hlavně tam, kde data přicházejí průběžně jako proud událostí.
{% endhint %}

### Klíčová slova async a await

Metodu označíme modifikátorem **`async`** a v jejím těle použijeme **`await`** před voláním asynchronní operace. Klíčové slovo `await` říká: „počkej na dokončení úlohy, ale zatím neblokuj vlákno; až bude hotová, pokračuj dalším řádkem“.

```csharp
static async Task<string> StahniAsync(string adresa)
{
    using var klient = new HttpClient();
    Console.WriteLine("Zahajuji stahování...");
    string obsah = await klient.GetStringAsync(adresa);
    Console.WriteLine("Staženo.");
    return obsah;
}
```

Kód vypadá jako synchronní: příkazy se provádějí v pořadí a výsledek `await` se uloží do proměnné. Za běhu se ale vlákno při čekání na síť uvolní. Podle konvence názvy asynchronních metod končí příponou `Async`.

{% hint style="info" %}
Přípona je důležité, protože obecně programátor, pokud se neseznámí s definicí funkce, nemusí nutně poznat, zda se jedná o funkci synchronní (= blokující) nebo asynchronní (= neblokující).
{% endhint %}

### Návratové typy Task a Task\<T>

Asynchronní metoda vrací jeden z následujících typů. **`Task`** znamená, že metoda nevrací hodnotu (obdoba `void`), **`Task<T>`** že vrátí hodnotu typu `T`. Uvnitř metody ale používáme běžné `return hodnota;` a kompilátor jej zabalí do `Task<T>`.

```csharp
static async Task VypisAsync()                  // bez hodnoty
{
    await Task.Delay(500);
    Console.WriteLine("Hotovo");
}

static async Task<int> SectiAsync(int a, int b) // s hodnotou
{
    await Task.Delay(500);
    return a + b;                               // zabalí se do Task<int>
}
```

Existuje i `async void`, ale používá se výhradně u obslužných metod událostí, protože jeho výjimky nelze zachytit a nelze na něj počkat. Jinde se mu vyhýbáme.

{% hint style="warning" %}
Je důležité si uvědomit, že `return xy`, kde `xy` je proměnný v výsledkem, lze použít pouze pokud:

* `xy calculate()` , tj. blokující volání, nebo
* `async Task<xy> calculateAsync()`, tj. neblokující volání.

Častou chybou je zapomenutí klíčového slova `async` v deklaraci metody, která způsobí, že `return` očekává `Task<XY>` namísto `XY`.
{% endhint %}

### Spuštění asynchronní metody

Asynchronní metodu **spustíme** prostým zavoláním. Ta začne běžet synchronně až k prvnímu `await`, který nedokončil operaci, a vrátí objekt `Task`. Pokud jej nikam neuložíme ani nepoužijeme `await`, metoda běží „sama“ a my o výsledek či výjimku přijdeme. V konzolové aplikaci můžeme použít `await` přímo na nejvyšší úrovni.

```csharp
Task uloha = VypisAsync();      // spuštěno, nečekáme
Console.WriteLine("Hlavní program pokračuje.");
await uloha;                    // nyní počkáme na dokončení
```

### Čekání na dokončení asynchronní operace

Standardním způsobem čekání je `await`, který uvolní vlákno a vrátí výsledek úlohy. Alternativou je `task.Result` nebo `task.Wait()`, které vlákno **zablokují** a v aplikacích s grafickým rozhraním mohou způsobit uváznutí (_deadlock_). Proto se jim vyhýbáme.

```csharp
int soucet = await SectiAsync(2, 3);
Console.WriteLine(soucet);          // 5

// int spatne = SectiAsync(2, 3).Result;   // blokuje, hrozí deadlock
```

{% hint style="warning" %}
Pravidlo „async až dolů“: pokud voláte asynchronní metodu, volejte ji také asynchronně, tedy pomocí `await`, a proveďte stejnou úpravu i v metodě, která ji volá. Míchání `await` a blokujícího čekání je častým zdrojem problémů.
{% endhint %}

## Task.WhenAll a Task.WhenAny

Nezávislé operace není třeba spouštět jednu po druhé. Můžeme je zahájit všechny najednou a počkat na všechny. **`Task.WhenAll`** čeká na dokončení všech úloh a vrátí pole výsledků. **`Task.WhenAny`** čeká na dokončení první z nich.

```csharp
static async Task<int> NacteniAsync(string nazev, int ms)
{
    await Task.Delay(ms);
    Console.WriteLine($"{nazev} hotovo");
    return ms;
}

// sekvenčně: trvá přibližně 3 sekundy
int a = await NacteniAsync("A", 1000);
int b = await NacteniAsync("B", 2000);

// souběžně: trvá přibližně 2 sekundy
Task<int> t1 = NacteniAsync("A", 1000);
Task<int> t2 = NacteniAsync("B", 2000);
int[] vysledky = await Task.WhenAll(t1, t2);
Console.WriteLine(vysledky.Sum());   // 3000

Task<int> prvni = await Task.WhenAny(t1, t2);   // první dokončená úloha
```

Sekvenční varianta čeká na každou operaci zvlášť, souběžná je zahájí obě a čeká na delší z nich. Souběžné spuštění je výrazně rychlejší, pokud jsou operace na sobě nezávislé.

{% hint style="info" %}
Pozor, že ošetření výjimky se pro každou z výše uvedených metod liší a bude ukázáno dále.
{% endhint %}

## CancellationToken a rušení operací

Dlouho trvající operaci chceme někdy předčasně ukončit, například když uživatel klikne na „Zrušit“. K tomu slouží **`CancellationToken`**. Zdroj tokenu (`CancellationTokenSource`) vydá token a příkazem `Cancel()` jej zruší. Asynchronní metoda token přijme jako parametr, předává jej dále a při zrušení se vyvolá `OperationCanceledException`.

```csharp
static async Task PracujAsync(CancellationToken token)
{
    for (int i = 1; i <= 10; i++)
    {
        token.ThrowIfCancellationRequested();   // vyhodí výjimku, pokud je zrušeno
        Console.WriteLine($"Krok {i}");
        await Task.Delay(500, token);           // delay reaguje na zrušení sám
    }
}

using var zdroj = new CancellationTokenSource();
zdroj.CancelAfter(1200);                        // zruš po 1,2 s

try
{
    await PracujAsync(zdroj.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Operace byla zrušena.");
}
```

Program provede několik kroků, po 1,2 s dojde ke zrušení a vyvolá se `OperationCanceledException`, kterou zachytíme. Rušení je **kooperativní**: operace sama musí token sledovat a ukončit se.

{% hint style="warning" %}
Všimněte si, že asynchronní metoda musí **sama** kontrolovat, zda je požadováno zrušení přes `CancellationToken` a případné přerušení výpočtu realizovat. Nejedná se o automatický mechanismus a pokud bude asynchronní funkce stav tokenu ignorovat, k žádnému přerušení nedojde.
{% endhint %}

## Zpracování výjimek v asynchronních metodách

Výjimka vzniklá v asynchronní metodě se uloží do objektu `Task` a vyvolá se až při `await`. Zachytíme ji proto obyčejným `try`/`catch` okolo `await`, tak jako u synchronního kódu.

```csharp
static async Task SelhAsync()
{
    await Task.Delay(100);
    throw new InvalidOperationException("Něco se pokazilo.");
}

try
{
    await SelhAsync();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);   // Něco se pokazilo.
}
```

Pokud čekáme pomocí `Task.WhenAll` nebo `Task.WhenAny`, výjimky se chovají odlišně, což ukazují následující pododdíly.

### Čekání a výjimky u Task.WhenAll

`Task.WhenAll` dokončí až tehdy, když skončí **všechny** úlohy, a to i když některá z nich selže. Pokud selže víc úloh, `await` vyvolá jen první z výjimek, a to v pořadí, v jakém jsme úlohy předali. Všechny výjimky najdeme ve vlastnosti `Exception.InnerExceptions` úlohy, kterou `WhenAll` vrátil. Proto si úlohu před `await` uložíme do proměnné.

```csharp
static async Task SelhAsync(string nazev, int ms)
{
    await Task.Delay(ms);
    throw new InvalidOperationException($"Chyba {nazev}");
}

Task vsechny = Task.WhenAll(SelhAsync("A", 100), SelhAsync("B", 200));

try
{
    await vsechny;
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);                       // Chyba A, jen první výjimka

    foreach (var vnitrni in vsechny.Exception!.InnerExceptions)
    {
        Console.WriteLine(vnitrni.Message);              // Chyba A, Chyba B
    }
}
```

`await` rozbalí z `AggregateException` první vnořenou výjimku, aby se kód choval podobně jako synchronní. Zdroj všech chyb najdeme až v proměnné `vsechny`. Pokud bychom na úlohu čekali synchronně pomocí `.Wait()` nebo `.Result`, dostali bychom přímo `AggregateException` se všemi chybami, ale takové čekání se v asynchronním kódu nedoporučuje.

### Čekání a výjimky u Task.WhenAny

`Task.WhenAny` dokončí, jakmile skončí **první** z úloh, a vrátí právě tuto úlohu. Sám výjimku nevyvolá, a to ani když první dokončená úloha selhala. Chyba je uložena v úloze a vyvolá se až při `await` na ní. Zbývající úlohy běží dál a jejich případné chyby nikdo nezpracuje, pokud na ně nepočkáme.

```csharp
static async Task<int> VratAsync(int hodnota, int ms)
{
    await Task.Delay(ms);
    return hodnota;
}

Task<int> pomala = VratAsync(1, 500);
Task prvni = await Task.WhenAny(pomala, SelhAsync("C", 100));

Console.WriteLine(prvni.IsFaulted);    // True, výjimka zatím nebyla vyvolána

try
{
    await prvni;                       // až teď se výjimka vyvolá
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);     // Chyba C
}

await pomala;                          // dokončíme i ostatní úlohy
```

Obvyklý vzor je `WhenAny` použít v cyklu: vybereme dokončenou úlohu, zpracujeme ji (včetně `try`/`catch` okolo `await`), odebereme ze seznamu a znovu čekáme na zbývající. Tak zpracováváme výsledky v pořadí dokončení.

## Asynchronní metody v .NET knihovnách

Většina knihovních operací, které čekají na vnější zdroj, má asynchronní variantu s příponou `Async`: `HttpClient.GetStringAsync`, `File.ReadAllTextAsync`, `StreamReader.ReadLineAsync` nebo `DbContext.SaveChangesAsync` v Entity Frameworku. Pokud existují, používáme je místo synchronních verzí.

```csharp
string text = await File.ReadAllTextAsync("data.txt");
Console.WriteLine(text.Length);
```

Uživatelská rozhraní využívají asynchronní metody tak, že obslužná metoda události je označena `async` a použije `await`, takže okno během operace nezamrzne.

## Best practices při návrhu asynchronních metod

Několik zásad se vyplatí dodržovat:

* Asynchronní metodu pojmenujeme s příponou `Async` a vrací `Task` nebo `Task<T>`, ne `void`. Používáme `await` a nikoli `.Result` nebo `.Wait()`.
* Asynchronní kód je „nakažlivý“: pokud jedna metoda volá asynchronní, bývá sama asynchronní, a to až po vstupní bod.
* U dlouho trvajících operací nabídneme parametr `CancellationToken`.
* Nezávislé úlohy spouštíme souběžně pomocí `Task.WhenAll`.
* Také nepoužíváme `async`, pokud metoda nic neočekává: pro výsledek, který již známe, stačí `Task.FromResult(hodnota)`.
* Samotné `async` a `await` nezrychlují výpočet. Pomáhají, když program **čeká** na vnější zdroj, nikoli když **počítá**.

Poslední bod je častým zdrojem nedorozumění, a proto jej rozvedeme. Klíčová slova `async` a `await` zajišťují, že vlákno **nečeká zbytečně**. Pokud ale metoda jen počítá, vlákno žádné čekání nemá a `async` nemá co ušetřit: výpočet na jednom vlákně trvá stejně dlouho, ať je metoda označena `async`, či ne. S použitím asynchronních přístupů však můžeme výpočetně náročnou práci **rozdělit na více nezávislých úloh** a každou spustíme na vlastním vlákně, například pomocí `Task.Run`, mohou na čtyřech jádrech běžet skutečně současně a celek bude zhruba čtyřikrát rychlejší. Zrychlení tedy nepřináší `async`, ale **paralelismus**, tedy současné provádění na více jádrech.

```csharp
using System.Diagnostics;

static long Spocti(int n)
{
    long soucet = 0;
    for (int i = 0; i < n; i++) soucet += i % 7;
    return soucet;
}

var casovac = Stopwatch.StartNew();
for (int i = 0; i < 4; i++) Spocti(300_000_000);        // čtyři výpočty po sobě
Console.WriteLine($"Postupně: {casovac.ElapsedMilliseconds} ms");

casovac.Restart();
var ulohy = Enumerable.Range(0, 4).Select(_ => Task.Run(() => Spocti(300_000_000)));
await Task.WhenAll(ulohy);                              // čtyři výpočty současně
Console.WriteLine($"Paralelně: {casovac.ElapsedMilliseconds} ms");
```

Na počítači se čtyřmi volnými jádry bude druhá varianta zhruba čtyřikrát rychlejší, přesné časy závisí na procesoru. Zrychlení nikdy nebývá dokonalé: jádra sdílejí paměť a procesor také obsluhuje jiné programy, takže běh se přibližuje ideálu jen u úloh, které na sobě nezávisejí. Paralelní zpracování má navíc svoje úskalí, zejména když úlohy sdílejí společná data, protože hrozí chybné výsledky při současném zápisu. Tato problematika překračuje rozsah této opory, a proto ji zde dále nerozebíráme. Základní rizika jsou stručně popsána v [asynchronni-programovani-rozsireni.md](asynchronni-programovani-rozsireni.md "mention").

## Shrnutí

**Synchronní** kód čeká na dokončení každé operace, **asynchronní** nechá vlákno mezitím pracovat jinde. **Blokující** operace vlákno zadrží, **neblokující** jej uvolní. V .NET je model založen na objektech **`Task`** a klíčových slovech **`async`** a **`await`**, která umožňují psát asynchronní kód lineárně. Metody vracejí `Task` nebo `Task<T>`, `async void` používáme jen u obslužných metod událostí. Na dokončení čekáme pomocí `await`, ne pomocí `.Result`. Nezávislé úlohy lze spouštět souběžně a čekat na ně pomocí **`Task.WhenAll`** a **`Task.WhenAny`**. K předčasnému ukončení slouží **`CancellationToken`**, výjimky se zachytávají okolo `await` a knihovny nabízejí asynchronní metody s příponou `Async`. Další témata, jako vzor TAP, `Task.Run`, `SynchronizationContext`, `IAsyncEnumerable<T>`, `ValueTask`, rizika souběhu nebo iterátory `yield`, najdete v [asynchronni-programovani-rozsireni.md](asynchronni-programovani-rozsireni.md "mention") .
