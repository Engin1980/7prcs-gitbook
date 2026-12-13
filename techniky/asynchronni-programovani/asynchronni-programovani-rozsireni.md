# Asynchronní programování - rozšíření

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](./) a není nezbytným minimem. Vysvětlíme zde vzor TAP, použití `Task.Run`, synchronizační kontext, asynchronní proudy, typ `ValueTask`, rizika souběžného provádění a iterátory `yield`.

## Task-based Asynchronous Pattern (TAP)

**TAP** (_Task-based Asynchronous Pattern_) je doporučený vzor pro asynchronní API v .NET, který jsme v základní části používali. Asynchronní operace je metoda, která se pojmenuje s příponou `Async`, vrací `Task` nebo `Task<T>`, vrací se rychle (neblokuje) a podle potřeby přijímá `CancellationToken`. Starší modely, jako `BeginXxx`/`EndXxx` nebo události dokončení, jsou dnes považovány za zastaralé a pro nový kód jej používáme výhradně.

## Task.Run a jeho vhodné použití

**`Task.Run`** spustí zadaný kód na vlákně z fondu vláken a vrací úlohu, na kterou lze čekat. Je určen pro **výpočetně náročnou práci** (_CPU-bound_), která by jinak zablokovala důležité vlákno, například vlákno uživatelského rozhraní. Pro operace, které jen čekají na vnější zdroj (_I/O-bound_), jej nepotřebujeme, protože pro ně existují přirozeně asynchronní metody.

```csharp
static long HeavyComputation()
{
    long sum = 0;
    for (int i = 0; i < 500_000_000; i++) sum += i;
    return sum;
}

long result = await Task.Run(() => HeavyComputation());
Console.WriteLine(result);
```

Výpočet probíhá na vlákně z fondu a volající vlákno zůstane volné. `Task.Run` však neuspíší samotný výpočet, jen jej přesune. V knihovnách a v kódu serverů jím běžně „neobalujeme“ asynchronní metody, protože tím žádný užitek nevznikne.

## SynchronizationContext

**`SynchronizationContext`** určuje, **na kterém vlákně** se provede pokračování po `await`. V aplikacích s grafickým rozhraním (WinForms, WPF) je kontext svázán s vláknem uživatelského rozhraní, takže po `await` se kód vrátí na toto vlákno a lze bezpečně pracovat s ovládacími prvky. V konzolových programech a v ASP.NET Core žádný takový kontext není a pokračování běží na libovolném vláknu fondu.

```csharp
// v obslužné metodě tlačítka ve WinForms
private async void Button_Click(object sender, EventArgs e)
{
    string text = await File.ReadAllTextAsync("data.txt");
    label.Text = text;     // jsme zpět na vlákně UI, přístup je bezpečný
}
```

V knihovnách, které nepracují s ovládacími prvky, se někdy používá `await úloha.ConfigureAwait(false)`, které říká, že se do původního kontextu není třeba vracet. Zrychluje se tím práce a omezuje riziko uváznutí.

Kontext se při `await` **zachytí automaticky**, nemusíme jej tedy o nic žádat. Ovlivnit lze jen to, zda se pokračování do zachyceného kontextu vrátí: `ConfigureAwait(true)` je výchozí chování, `ConfigureAwait(false)` se do kontextu nevrací a pokračování poběží na vlákně z fondu. Samotný kontext se v běžných aplikacích nenastavuje, vytváří jej framework (WinForms, WPF). Existuje sice metoda `SynchronizationContext.SetSynchronizationContext`, jejíž použití však patří spíše do knihoven a testů.

```csharp
string text = await File.ReadAllTextAsync("data.txt").ConfigureAwait(false);
// pokračování může běžet na jiném vlákně než původní kód
```

{% hint style="warning" %}
Po `ConfigureAwait(false)` se nesmíme dotýkat ovládacích prvků, protože nejsme na vlákně uživatelského rozhraní. V kódu aplikací, který s ovládacími prvky pracuje, jej proto nepoužíváme.
{% endhint %}

## IAsyncEnumerable\<T> a await foreach

**`IAsyncEnumerable<T>`** představuje posloupnost, jejíž prvky přicházejí asynchronně, například stránky z webového API nebo řádky velkého souboru. Prochází se cyklem **`await foreach`**, který na každý další prvek čeká neblokujícím způsobem.

```csharp
static async IAsyncEnumerable<int> GenerateAsync()
{
    for (int i = 1; i <= 3; i++)
    {
        await Task.Delay(300);
        yield return i;
    }
}

await foreach (int number in GenerateAsync())
{
    Console.WriteLine(number);   // 1, 2, 3 s odstupem 300 ms
}
```

Metoda kombinuje `async` a `yield return`: prvky předává postupně, jakmile jsou hotové, a spotřebitel je zpracovává průběžně.

Složitější příklad: chceme stáhnout pět webových stránek najednou a každou uložit do souboru **v pořadí, v jakém se stahování dokončí**, nikoli v pořadí, v jakém jsme je zahájili. Metoda zahájí všechna stahování, v cyklu čeká pomocí `Task.WhenAny` na tu nejrychlejší a každou hotovou stránku předá spotřebiteli pomocí `yield return`. Spotřebitel ji ihned uloží, zatímco ostatní stránky se dál stahují.

```csharp
static async Task<(string Address, string Text)> DownloadAsync(HttpClient client, string address)
{
    string text = await client.GetStringAsync(address);
    return (address, text);
}

static async IAsyncEnumerable<(string Address, string Text)> DownloadAllAsync(IEnumerable<string> addresses, int maximum)
{
    using var client = new HttpClient();
    var tasks = addresses.Select(a => DownloadAsync(client, a)).ToList();
    int count = 0;

    while (tasks.Count > 0)
    {
        if (count >= maximum)
        {
            yield break;                         // předčasný konec posloupnosti
        }

        Task<(string Address, string Text)> completed = await Task.WhenAny(tasks);
        tasks.Remove(completed);
        count++;
        yield return await completed;               // předáme další hotovou stránku
    }
}

var addresses = new[]
{
    "https://example.com", "https://www.microsoft.com", "https://learn.microsoft.com",
    "https://dotnet.microsoft.com", "https://www.wikipedia.org"
};

int position = 0;
await foreach (var (address, text) in DownloadAllAsync(addresses, maximum: 5))
{
    position++;
    await File.WriteAllTextAsync($"stranka{position}.html", text);
    Console.WriteLine($"{position}. uloženo: {address} ({text.Length} znaků)");
}
```

Příkaz **`yield return`** vrátí spotřebiteli jeden prvek a metoda se na tomto místě pozastaví, dokud si spotřebitel nevyžádá další. Příkaz **`yield break`** posloupnost ukončí, aniž by se došlo na konec metody. V ukázce jej využijeme k tomu, aby metoda skončila po zadaném počtu stránek, přestože některá stahování ještě běží. Pořadí vypsaných adres se může při každém spuštění lišit, protože závisí na rychlosti serverů. Stejné příkazy `yield return` a `yield break` lze použít i v běžné (synchronní) metodě, která vrací `IEnumerable<T>`:

```csharp
static IEnumerable<int> EvenNumbers(int limit)
{
    for (int i = 0; i <= limit; i += 2)
    {
        if (i > 10)
        {
            yield break;        // konec, i když limit nebyl dosažen
        }

        yield return i;
    }
}

Console.WriteLine(string.Join(", ", EvenNumbers(100)));   // 0, 2, 4, 6, 8, 10
```

## ValueTask a ValueTask\<T>

**`ValueTask<T>`** je struktura, která může nést buď hotový výsledek, nebo úlohu. U metod, které často dokončí synchronně, například při přečtení hodnoty z vyrovnávací paměti, tak umožní vyhnout se alokaci objektu `Task` na haldě. Je to optimalizace pro často volaný kód. Má omezení: na `ValueTask` lze čekat jen jednou a nesmí se čekat souběžně z více míst. Pokud si nejsme jisti, použijeme běžný `Task`.

```csharp
static ValueTask<int> GetValueAsync(Dictionary<int, int> cache, int key)
{
    if (cache.TryGetValue(key, out int value))
        return new ValueTask<int>(value);          // bez alokace úlohy
    return new ValueTask<int>(LoadValueAsync(key));
}

static async Task<int> LoadValueAsync(int key)
{
    await Task.Delay(100);
    return key * 2;
}
```

## Rizika paralelního vykonávání v asynchronních přístupech

Souběžné provádění vede ke dvěma typickým problémům. **Souběh** (_race condition_) vzniká, když více úloh současně čte a zapisuje společná data a výsledek závisí na náhodném pořadí provedení. **Uváznutí** (_deadlock_) vzniká, když na sebe úlohy navzájem čekají a žádná nemůže pokračovat.

```csharp
int count = 0;
var tasks = Enumerable.Range(0, 1000)
    .Select(_ => Task.Run(() => count++));      // nebezpečné: souběh
await Task.WhenAll(tasks);
Console.WriteLine(count);                        // často méně než 1000
```

Operace `count++` není nedělitelná: dvě úlohy mohou přečíst stejnou hodnotu a obě zapsat tu samou zvýšenou o jedna, takže se jedna změna ztratí. Řešením je sdílená data chránit zámkem (`lock`), použít atomické operace (`Interlocked.Increment`) nebo se sdílení vyhnout. Typický deadlock vznikne, když v aplikaci s grafickým rozhraním blokujeme čekání pomocí `.Result` na úlohu, jejíž pokračování se potřebuje vrátit na vlákno, které právě blokujeme. Proto se držíme pravidla „async až dolů“.

Tyto asynchronní přístupy (lock, atomické operace, ...) však překračují rámec této studijní opory.

{% hint style="info" %}
Další informace najdete v dokumentaci Microsoft Learn: [Asynchronní programování](https://learn.microsoft.com/cs-cz/dotnet/csharp/asynchronous-programming/), [Vlákna a synchronizace](https://learn.microsoft.com/cs-cz/dotnet/standard/threading/) a [Paralelní programování](https://learn.microsoft.com/cs-cz/dotnet/standard/parallel-programming/).
{% endhint %}

## Shrnutí

**TAP** je doporučený vzor asynchronních API s metodami `Async`. **`Task.Run`** přesouvá výpočetně náročnou práci na jiné vlákno, nehodí se pro I/O operace. **`SynchronizationContext`** určuje, na kterém vlákně se provede pokračování po `await`. **`IAsyncEnumerable<T>`** a `await foreach` zpracovávají postupně přicházející prvky. **`ValueTask`** je optimalizace pro metody, které často dokončí synchronně. Při souběžném provádění hrozí **souběh** a **uváznutí**. Iterátory s **`yield return`** a **`yield break`** vytvářejí posloupnosti po jednotlivých prvcích a jejich asynchronní varianta spojuje tuto vlastnost s `await`.
