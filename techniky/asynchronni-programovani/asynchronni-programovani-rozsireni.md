# Asynchronní programování - Extended

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](README.md) a není nezbytným minimem. Vysvětlíme zde vzor TAP, použití `Task.Run`, synchronizační kontext, asynchronní proudy, typ `ValueTask`, rizika souběžného provádění a iterátory `yield`.

## Task-based Asynchronous Pattern (TAP)

**TAP** (*Task-based Asynchronous Pattern*) je doporučený vzor pro asynchronní API v .NET, který jsme v základní části používali. Asynchronní operace je metoda, která se pojmenuje s příponou `Async`, vrací `Task` nebo `Task<T>`, vrací se rychle (neblokuje) a podle potřeby přijímá `CancellationToken`. Starší modely, jako `BeginXxx`/`EndXxx` nebo události dokončení, jsou dnes považovány za zastaralé a pro nový kód jej používáme výhradně.

## Task.Run a jeho vhodné použití

**`Task.Run`** spustí zadaný kód na vlákně z fondu vláken a vrací úlohu, na kterou lze čekat. Je určen pro **výpočetně náročnou práci** (*CPU-bound*), která by jinak zablokovala důležité vlákno, například vlákno uživatelského rozhraní. Pro operace, které jen čekají na vnější zdroj (*I/O-bound*), jej nepotřebujeme, protože pro ně existují přirozeně asynchronní metody.

```csharp
static long NarocnyVypocet()
{
    long soucet = 0;
    for (int i = 0; i < 500_000_000; i++) soucet += i;
    return soucet;
}

long vysledek = await Task.Run(() => NarocnyVypocet());
Console.WriteLine(vysledek);
```

Výpočet probíhá na vlákně z fondu a volající vlákno zůstane volné. `Task.Run` však neuspíší samotný výpočet, jen jej přesune. V knihovnách a v kódu serverů jím běžně „neobalujeme“ asynchronní metody, protože tím žádný užitek nevznikne.

## SynchronizationContext

**`SynchronizationContext`** určuje, **na kterém vlákně** se provede pokračování po `await`. V aplikacích s grafickým rozhraním (WinForms, WPF) je kontext svázán s vláknem uživatelského rozhraní, takže po `await` se kód vrátí na toto vlákno a lze bezpečně pracovat s ovládacími prvky. V konzolových programech a v ASP.NET Core žádný takový kontext není a pokračování běží na libovolném vláknu fondu.

```csharp
// v obslužné metodě tlačítka ve WinForms
private async void Button_Click(object sender, EventArgs e)
{
    string text = await File.ReadAllTextAsync("data.txt");
    popisek.Text = text;     // jsme zpět na vlákně UI, přístup je bezpečný
}
```

V knihovnách, které nepracují s ovládacími prvky, se někdy používá `await úloha.ConfigureAwait(false)`, které říká, že se do původního kontextu není třeba vracet. Zrychluje se tím práce a omezuje riziko uváznutí.

## IAsyncEnumerable\<T\> a await foreach

**`IAsyncEnumerable<T>`** představuje posloupnost, jejíž prvky přicházejí asynchronně, například stránky z webového API nebo řádky velkého souboru. Prochází se cyklem **`await foreach`**, který na každý další prvek čeká neblokujícím způsobem.

```csharp
static async IAsyncEnumerable<int> GenerujAsync()
{
    for (int i = 1; i <= 3; i++)
    {
        await Task.Delay(300);
        yield return i;
    }
}

await foreach (int cislo in GenerujAsync())
{
    Console.WriteLine(cislo);   // 1, 2, 3 s odstupem 300 ms
}
```

Metoda kombinuje `async` a `yield return`: prvky předává postupně, jakmile jsou hotové, a spotřebitel je zpracovává průběžně.

## ValueTask a ValueTask\<T\>

**`ValueTask<T>`** je struktura, která může nést buď hotový výsledek, nebo úlohu. U metod, které často dokončí synchronně, například při přečtení hodnoty z vyrovnávací paměti, tak umožní vyhnout se alokaci objektu `Task` na haldě. Je to optimalizace pro často volaný kód. Má omezení: na `ValueTask` lze čekat jen jednou a nesmí se čekat souběžně z více míst. Pokud si nejsme jisti, použijeme běžný `Task`.

```csharp
static ValueTask<int> VratHodnotuAsync(Dictionary<int, int> cache, int klic)
{
    if (cache.TryGetValue(klic, out int hodnota))
        return new ValueTask<int>(hodnota);          // bez alokace úlohy
    return new ValueTask<int>(NacistAsync(klic));
}

static async Task<int> NacistAsync(int klic)
{
    await Task.Delay(100);
    return klic * 2;
}
```

## Rizika paralelního vykonávání v asynchronních přístupech

Souběžné provádění vede ke dvěma typickým problémům. **Souběh** (*race condition*) vzniká, když více úloh současně čte a zapisuje společná data a výsledek závisí na náhodném pořadí provedení. **Uváznutí** (*deadlock*) vzniká, když na sebe úlohy navzájem čekají a žádná nemůže pokračovat.

```csharp
int pocet = 0;
var ulohy = Enumerable.Range(0, 1000)
    .Select(_ => Task.Run(() => pocet++));      // nebezpečné: souběh
await Task.WhenAll(ulohy);
Console.WriteLine(pocet);                        // často méně než 1000
```

Operace `pocet++` není nedělitelná: dvě úlohy mohou přečíst stejnou hodnotu a obě zapsat tu samou zvýšenou o jedna, takže se jedna změna ztratí. Řešením je sdílená data chránit zámkem (`lock`), použít atomické operace (`Interlocked.Increment`) nebo se sdílení vyhnout. Typický deadlock vznikne, když v aplikaci s grafickým rozhraním blokujeme čekání pomocí `.Result` na úlohu, jejíž pokračování se potřebuje vrátit na vlákno, které právě blokujeme. Proto se držíme pravidla „async až dolů“.

## Async streams

Pojem **asynchronní proudy** (*async streams*) označuje právě `IAsyncEnumerable<T>` v kombinaci s `await foreach`, jak byl představen výše. Uplatní se u dat, která přicházejí postupně a nechceme čekat na celek, například při čtení velké odpovědi ze serveru nebo při zpracování zpráv z fronty.

## Yield return a yield break – iterátory

**Iterátor** je metoda, která vrací posloupnost hodnot a produkuje je po jedné pomocí **`yield return`**. Místo sestavování celého seznamu se každý další prvek vypočítá až v okamžiku, kdy jej cyklus požaduje. Příkaz **`yield break`** posloupnost předčasně ukončí.

```csharp
static IEnumerable<int> Sude(int maximum)
{
    for (int i = 0; i <= maximum; i += 2)
    {
        yield return i;
    }
}

foreach (int c in Sude(10))
{
    Console.Write(c + " ");   // 0 2 4 6 8 10
}

static IEnumerable<string> PrvniDva(IEnumerable<string> zdroj)
{
    int pocet = 0;
    foreach (string s in zdroj)
    {
        if (pocet++ == 2) yield break;
        yield return s;
    }
}
```

Metoda se provádí postupně: po každém `yield return` se zastaví a při další žádosti pokračuje. Díky tomu lze pracovat i s velmi dlouhými nebo nekonečnými posloupnostmi.

## Async iterators a await foreach

**Asynchronní iterátor** je iterátor, který je zároveň `async`. Vrací `IAsyncEnumerable<T>`, uvnitř používá `await` a `yield return` a spotřebovává se cyklem `await foreach`. Konkrétní příklad jsme uvedli výše u `GenerujAsync`. Spojuje výhody obou přístupů: líné produkování prvků a neblokující čekání.

## Shrnutí

**TAP** je doporučený vzor asynchronních API s metodami `Async`. **`Task.Run`** přesouvá výpočetně náročnou práci na jiné vlákno, nehodí se pro I/O operace. **`SynchronizationContext`** určuje, na kterém vlákně se provede pokračování po `await`. **`IAsyncEnumerable<T>`** a `await foreach` zpracovávají postupně přicházející prvky. **`ValueTask`** je optimalizace pro metody, které často dokončí synchronně. Při souběžném provádění hrozí **souběh** a **uváznutí**. Iterátory s **`yield return`** a **`yield break`** vytvářejí posloupnosti po jednotlivých prvcích a jejich asynchronní varianta spojuje tuto vlastnost s `await`.
