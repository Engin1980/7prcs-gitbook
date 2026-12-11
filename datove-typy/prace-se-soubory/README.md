# Práce se soubory

Programy, které si nic nepamatují, se po ukončení vrátí do výchozího stavu. Aby si uchovaly nastavení, uživatelská data nebo výsledky výpočtů, ukládají je do **souborů**. Platforma .NET nabízí pro práci se soubory a složkami bohatou sadu tříd ve jmenném prostoru `System.IO`. V této kapitole se nejprve podíváme, co jsou jmenné prostory, a potom na třídy `File`, `Directory`, `Path`, `FileInfo` a `DirectoryInfo`, kterými pracujeme se souborovým systémem: vytváříme, mažeme, kopírujeme a přesouváme soubory a čteme a zapisujeme textové soubory. Dále si ukážeme práci s proudy dat (`Stream` a `FileStream`), čtení a zápis pomocí `StreamReader` a `StreamWriter`, správné uvolňování prostředků příkazem `using` a ošetření chyb při práci se soubory. Příklady jsou psány pro Windows a odlišnosti pro Linux a macOS jsou zmíněny tam, kde se vyskytují.

## Jmenné prostory (namespace)

**Jmenný prostor** (_namespace_) je způsob, jak seskupit související typy a vyhnout se kolizím jmen. Třída `File` se nachází ve jmenném prostoru `System.IO`, takže její plný název je `System.IO.File`. Aby se nemuselo psát vždy celé, uvedeme na začátku souboru příkaz `using`:

```csharp
using System.IO;

string text = File.ReadAllText("data.txt");   // místo System.IO.File.ReadAllText
```

V moderních projektech je `System.IO` k dispozici automaticky díky _implicit usings_. Vlastní kód také organizujeme do jmenných prostorů (`namespace MojeAplikace;`), jak jsme viděli v kapitole o jazyce C#.

## Jmenný prostor System.IO

Jmenný prostor **`System.IO`** obsahuje typy pro vstup a výstup: práci se soubory a složkami, proudy dat a čtení a zápis textu i binárních dat. Typy lze rozdělit na dvě skupiny. Statické třídy `File`, `Directory` a `Path` nabízejí pohodlné jednorázové operace. Třídy `FileStream`, `StreamReader` a `StreamWriter` poskytují jemnější ovládání a zpracování po částech.

## Práce se souborovým systémem

### Třída File

Statická třída **`File`** nabízí metody pro práci s celými soubory. Nejpohodlnější jsou metody, které soubor přečtou nebo zapíšou jedním voláním.

```csharp
File.WriteAllText("pozdrav.txt", "Ahoj, světe");           // vytvoří / přepíše
string text = File.ReadAllText("pozdrav.txt");
Console.WriteLine(text);                                     // Ahoj, světe

File.AppendAllText("pozdrav.txt", "\nDruhý řádek");          // přidá na konec
Console.WriteLine(File.Exists("pozdrav.txt"));               // True
```

Metoda `WriteAllText` soubor vytvoří, nebo pokud existuje, **přepíše**. Pro přidání na konec slouží `AppendAllText`. Pro kontrolu existence souboru slouží `File.Exists`.

### Třída Directory

Statická třída **`Directory`** pracuje se složkami: vytváří je (`CreateDirectory`), maže (`Delete`), zjišťuje existenci (`Exists`) a vypisuje jejich obsah (`GetFiles`, `GetDirectories`).

```csharp
Directory.CreateDirectory("data");                       // nic se nestane, pokud už existuje

foreach (string soubor in Directory.GetFiles("data", "*.txt"))
{
    Console.WriteLine(soubor);
}
```

Druhý parametr metody `GetFiles` je vzor názvu. Pro prohledání i podsložek lze použít parametr `SearchOption.AllDirectories`.

### Třída Path

Statická třída **`Path`** pracuje s **cestami** jako s textem: spojuje je, rozděluje a získává jejich části. Nesahá na disk, takže soubor/složka nemusí existovat. Cesty nikdy nesestavujeme ručním spojováním textu, protože oddělovače se na různých systémech liší (`\` na Windows, `/` jinde).

```csharp
string cesta = Path.Combine("data", "zaznamy", "log.txt");
Console.WriteLine(cesta);                                // data\zaznamy\log.txt

Console.WriteLine(Path.GetFileName(cesta));              // log.txt
Console.WriteLine(Path.GetExtension(cesta));             // .txt
Console.WriteLine(Path.GetFileNameWithoutExtension(cesta)); // log
Console.WriteLine(Path.GetDirectoryName(cesta));         // data\zaznamy
```

Metoda `Path.Combine` doplní správný oddělovač podle operačního systému.

### Třídy FileInfo a DirectoryInfo

Třídy **`FileInfo`** a **`DirectoryInfo`** jsou objektovou obdobou statických tříd `File` a `Directory`. Vytvoříme instanci pro konkrétní soubor nebo složku a ptáme se na její vlastnosti. Hodí se, pokud s jedním souborem děláme více operací nebo potřebujeme jeho metadata.

```csharp
var info = new FileInfo("pozdrav.txt");

if (info.Exists)
{
    Console.WriteLine(info.Name);                 // pozdrav.txt
    Console.WriteLine(info.Length);               // velikost v bajtech
    Console.WriteLine(info.LastWriteTime);        // čas poslední změny
}

var slozka = new DirectoryInfo("data");
Console.WriteLine(slozka.GetFiles().Length);      // počet souborů ve složce
```

Statické třídy jsou praktičtější pro jednorázové operace, kdežto `FileInfo` a `DirectoryInfo` při opakovaném přístupu k témuž souboru.

### Vytváření a mazání souborů a adresářů

Soubor se vytvoří automaticky při prvním zápisu. Smazání provedou metody `File.Delete` a `Directory.Delete`. Složku, která není prázdná, odstraníme pouze s parametrem `recursive: true`, který smaže i celý její obsah.

```csharp
Directory.CreateDirectory("temp");
File.WriteAllText(Path.Combine("temp", "a.txt"), "obsah");

File.Delete(Path.Combine("temp", "a.txt"));
Directory.Delete("temp");                          // prázdnou složku
// Directory.Delete("temp", recursive: true);      // i s obsahem
```

{% hint style="danger" %}
Mazání je nevratné. Soubory smazané metodou `File.Delete` se nepřesouvají do koše. Před smazáním proto vždy zkontrolujte, že pracujete se správnou cestou, a metodu `Directory.Delete` s parametrem `recursive: true` používejte velmi opatrně.
{% endhint %}

### Kopírování a přesouvání souborů

Soubor zkopírujeme metodou `File.Copy` a přesuneme či přejmenujeme metodou `File.Move`. Pokud cílový soubor už existuje, `Copy` ve výchozím stavu vyvolá výjimku, a proto je třeba přepsání povolit třetím parametrem.

```csharp
File.Copy("pozdrav.txt", "zaloha.txt", overwrite: true);
File.Move("zaloha.txt", Path.Combine("data", "zaloha.txt"));
```

{% hint style="info" %}
Přejmenování souboru je ve skutečnosti přesun na stejné místo s jiným názvem.
{% endhint %}

### Čtení a zápis textových souborů

Vedle metod `ReadAllText` a `WriteAllText` existují varianty pro práci s **řádky**: `ReadAllLines` vrací pole řádků a `WriteAllLines` zapisuje kolekci řádků do souboru.

```csharp
string[] radky = { "Eva;30", "Jan;25", "Petr;41" };
File.WriteAllLines("lide.csv", radky);

foreach (string radek in File.ReadAllLines("lide.csv"))
{
    string[] casti = radek.Split(';');
    Console.WriteLine($"{casti[0]} je starý {casti[1]} let.");
}
```

Metody `ReadAll...` načtou celý soubor do paměti. Pro velmi rozsáhlé soubory proto zvolíme čtení po částech, jak ukazují následující oddíly. K postupnému čtení řádků slouží také `File.ReadLines`, které vrací řádky průběžně.

## Práce se soubory

### Třídy Stream a FileStream

**`Stream`** (proud) je abstrakce posloupnosti bajtů, ze které lze číst nebo do které lze zapisovat, bez ohledu na to, kde se data skutečně nacházejí. Soubor, síť nebo paměť jsou různé podoby téhož pojmu.

**`FileStream`** je proud, který pracuje se souborem na disku. Otevíráme jej s určením režimu a přístupu.

```csharp
using var proud = new FileStream("data.bin", FileMode.Create, FileAccess.Write);
byte[] data = { 72, 101, 106 };
proud.Write(data, 0, data.Length);
```

Režim `FileMode.Create` soubor vytvoří nebo přepíše, `Open` otevře existující, `Append` přidává na konec. Práce s bajty je nízkoúrovňová. Pro text je pohodlnější používat třídy `StreamReader` a `StreamWriter`.

{% hint style="info" %}
Otevření souboru znamená na úrovni operačního systému zabrání prostředku, který má být následně uvolněn. C# se o toto uvolnění umí postarat automaticky, pokud při deklaraci použijeme klíčové slovo `using`. Blíže bude vysvětleno níže.
{% endhint %}

### Třídy StreamReader a StreamWriter

**`StreamWriter`** zapisuje **text** do proudu a **`StreamReader`** jej čte. Zabalí proud bajtů a postarají se o převod znaků na bajty podle kódování (výchozím je UTF-8). Umožňují čtení a zápis po řádcích bez načtení celého souboru do paměti.

```csharp
using (var zapis = new StreamWriter("log.txt"))
{
    zapis.WriteLine("První řádek");
    zapis.WriteLine("Druhý řádek");
}

using (var cteni = new StreamReader("log.txt"))
{
    string? radek;
    while ((radek = cteni.ReadLine()) != null)
    {
        Console.WriteLine(radek);
    }
}
```

Metoda `ReadLine` vrací další řádek, a pokud je konec souboru, vrací `null`. Cyklus `while` proto běží, dokud je co číst. Pro přidání na konec existující soubor otevřeme s parametrem `append: true`.

### Otevírání a zavírání souborů

Otevřený soubor je prostředek operačního systému: může být zamčený pro ostatní programy a data se do něj nemusí zapsat, dokud proud nezavřeme nebo nevyprázdníme. Soubor je proto nutné **vždy zavřít**. Zapomenutí způsobí, že:

* soubor zůstane zamčený a nikdo jiný jej nemůže otevřít (ani pro čtení)
* zapsaná data se mohou ztratit - před zápisem se data drží kvůli výkonnosti v paměti a pokud program spadne, tak se data do souboru vůbec neuloží.&#x20;

Zavření zajišťuje metoda `Close` nebo `Dispose`, nejlépe automaticky pomocí `using`.

### Správné uvolňování prostředků pomocí using

Objekty, které drží prostředky, implementují rozhraní **`IDisposable`** a mají metodu `Dispose`. Příkaz **`using`** zaručí, že se `Dispose` zavolá na konci bloku, i když dojde k výjimce. Zapisuje se buď s blokem, nebo jako deklarace, která platí do konce aktuálního bloku.

```csharp
using (var zapis = new StreamWriter("a.txt"))
{
    zapis.WriteLine("Ahoj");
}   // zde se soubor uzavře

using var cteni = new StreamReader("a.txt");   // uzavře se na konci metody
Console.WriteLine(cteni.ReadToEnd());
```

{% hint style="warning" %}
Platí jednoduché pravidlo: kdykoli vytváříte objekt typu `Stream`, `StreamReader`, `StreamWriter`, `HttpClient` nebo jiný, který implementuje `IDisposable`, použijte `using`.
{% endhint %}

### Zpracování výjimek při práci se soubory

Práce se soubory je náchylná na chyby, protože se spoléhá na vnější svět: soubor nemusí existovat, může být používán jiným programem nebo k němu nemáme oprávnění. Nejčastějšími výjimkami jsou `FileNotFoundException`, `DirectoryNotFoundException`, `UnauthorizedAccessException` a obecná `IOException`. Zachycujeme je blokem `try`/`catch`, jak jsme se učili v kapitole o výjimkách - [vyjimky](../../techniky/vyjimky/ "mention")

```csharp
try
{
    string text = File.ReadAllText("neexistuje.txt");
    Console.WriteLine(text);
}
catch (FileNotFoundException)
{
    Console.WriteLine("Soubor nebyl nalezen.");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Nemáte oprávnění číst soubor.");
}
catch (IOException ex)
{
    Console.WriteLine($"Chyba při práci se souborem: {ex.Message}");
}
```

Specifičtější výjimky píšeme před obecnější `IOException`. U jednoduchých kontrol, například zda soubor existuje, lze použít `File.Exists`, ale ani tato kontrola nezaručí, že bude soubor při následném otevření stále dostupný (či zda k němu vůbec máme přístup), a proto výjimky ošetřujeme vždy.

{% hint style="info" %}
Při zadávání relativních cest (`"data.txt"`) se soubor hledá vzhledem k **pracovnímu adresáři** programu, který se při spuštění z Visual Studia obvykle liší od složky se zdrojovým kódem (`bin/Debug/...`). Pokud soubor nenajdete, zkontrolujte, kde se program spustil, například pomocí `Directory.GetCurrentDirectory()`.
{% endhint %}

```mermaid
flowchart LR
    A["Otevření souboru"] --> B["Čtení / zápis"] --> C["Zavření (using)"]
    A -.->|"výjimka"| D["Ošetření chyby (catch)"]
    B -.->|"výjimka"| D
```

## Shrnutí

**Jmenný prostor** seskupuje související typy a `using` zpřístupňuje jejich krátké názvy. Jmenný prostor **`System.IO`** nabízí třídy `File`, `Directory` a `Path` pro jednorázové operace, třídy `FileInfo` a `DirectoryInfo` pro objektový přístup. Soubory vytváříme, mažeme (`File.Delete`), kopírujeme (`File.Copy`) a přesouváme (`File.Move`) a text čteme a zapisujeme metodami `ReadAllText`, `WriteAllText`, `ReadAllLines` a `WriteAllLines`. Cesty sestavujeme metodou `Path.Combine`. Pro zpracování po částech používáme proudy `Stream` a `FileStream` a pro text třídy `StreamReader` a `StreamWriter`. Soubory musíme vždy zavřít, k čemuž slouží příkaz **`using`** a rozhraní `IDisposable`. Chyby jako `FileNotFoundException`, `UnauthorizedAccessException` a `IOException` ošetřujeme pomocí `try`/`catch`. Další témata, například `MemoryStream`, `BufferedStream`, binární data, asynchronní operace, `FileSystemWatcher`, kódování, JSON, bezpečnost a velké soubory, najdete v [rozšiřující části](prace-se-soubory-rozsireni.md).
