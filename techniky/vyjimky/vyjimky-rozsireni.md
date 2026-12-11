# Výjimky - Extended

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](README.md) a není nezbytným minimem. Ukážeme si vnořené bloky `try`, filtry výjimek, řetězení příčin, správné opětovné vyhození výjimky, rozhodování mezi výjimkou a návratovou hodnotou, osvědčené postupy a chování výjimek v asynchronních metodách a při práci se soubory.

## Vnořené bloky try-catch

Blok `try` lze vložit do jiného bloku `try`, `catch` i `finally`. Vnitřní blok zpracuje chyby, které umí vyřešit, a ostatní nechá projít do vnějšího bloku. Hodí se, když část operace smí selhat, aniž by se muselo přerušit celé zpracování.

```csharp
foreach (string soubor in new[] { "a.txt", "b.txt" })
{
    try
    {
        try
        {
            Console.WriteLine(File.ReadAllText(soubor).Length);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"{soubor} chybí, pokračujeme.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Neočekávaná chyba: {ex.Message}");
        break;
    }
}
```

Vnitřní blok ošetří chybějící soubor a cyklus pokračuje. Jiná chyba přejde do vnějšího bloku a zpracování se přeruší. S hlubokým vnořováním je ale třeba šetřit, protože snižuje čitelnost. Často je lepší část kódu vyčlenit do samostatné metody.

## Filtrování výjimek (when)

Za blokem `catch` lze uvést podmínku **`when`**. Blok se provede jen tehdy, je-li výjimka daného typu a podmínka je splněna, jinak se zkoumá další větev. Výhoda proti kontrole uvnitř bloku je, že pokud podmínka neplatí, výjimka se nezachytí a zásobník volání zůstane nezměněn.

```csharp
try
{
    Stahni("https://example.com");
}
catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
{
    Console.WriteLine("Stránka neexistuje.");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Jiná chyba sítě: {ex.Message}");
}
```

První větev reaguje jen na chybu 404, druhá na všechny ostatní chyby tohoto typu.

## Vnitřní výjimka (InnerException)

Vyskytne-li se chyba na nižší úrovni, je vhodné vyvolat výjimku srozumitelnou pro vyšší vrstvu a původní chybu v ní uchovat jako **vnitřní výjimku** (`InnerException`). Zachová se tak příčina, ze které lze dohledat skutečný zdroj problému.

```csharp
static string NactiNastaveni(string cesta)
{
    try
    {
        return File.ReadAllText(cesta);
    }
    catch (IOException ex)
    {
        throw new InvalidOperationException("Nastavení se nepodařilo načíst.", ex);
    }
}
```

Druhý parametr konstruktoru je původní výjimka. Volající ji získá z vlastnosti `ex.InnerException` a při výpisu celé výjimky se zobrazí i s příčinou.

## Zachování zásobníku volání při opětovném vyhození výjimky

Pokud výjimku zachytíme a potřebujeme ji poslat dál, například po zapsání do logu, musíme ji vyhodit příkazem `throw;` **bez** uvedení proměnné. Takto se zachová původní zásobník volání. Zápis `throw ex;` zásobník přepíše a ztratí se informace o tom, kde chyba skutečně vznikla.

```csharp
try
{
    Zpracuj();
}
catch (Exception ex)
{
    Console.WriteLine($"Logování: {ex.Message}");
    throw;          // správně, zásobník zůstane zachován
    // throw ex;    // špatně, zásobník začíná až zde
}
```

## Výjimky versus návratové chybové hodnoty

Chybu lze signalizovat výjimkou, nebo návratovou hodnotou, například `bool` či `null`. Výjimky jsou určeny pro skutečně **výjimečné** situace, které volající běžně neočekává (chybějící soubor, přerušené spojení). Pro očekávané a časté případy, jako je neplatný vstup uživatele, je vhodnější návratová hodnota, protože vyvolání a zachycení výjimky je výrazně pomalejší. Typickým příkladem je dvojice `int.Parse` (výjimka) a `int.TryParse` (návratová hodnota).

## Best practices při zpracování výjimek

Několik zásad se v praxi osvědčilo. Zachycujeme nejkonkrétnější typ výjimky a vyhýbáme se obecnému `catch (Exception)`, kromě míst na nejvyšší úrovni aplikace. Blok `catch` nenecháváme prázdný. Výjimky nepoužíváme k řízení běžného toku programu. K úklidu prostředků používáme `finally` nebo příkaz `using`. Vlastní výjimky dědíme od `Exception`, ne od `ApplicationException`. Zprávy píšeme tak, aby jasně říkaly, co se stalo, a neobsahují citlivé údaje, jako jsou hesla.

```csharp
using var soubor = new StreamReader("data.txt");   // soubor se uzavře i při výjimce
string? radek = soubor.ReadLine();
```

Příkaz `using` zajistí uvolnění prostředku i v případě výjimky, bez ručního psaní `finally`.

## Výjimky v asynchronních metodách

Výjimka vzniklá v metodě `async` se neposílá přímo volajícímu, ale uloží se do objektu `Task`. Vyvolá se až při čekání na dokončení pomocí `await`. Zachytíme ji tedy běžným `try`/`catch` kolem `await`. Podrobně se tématu věnuje kapitola o asynchronním programování.

```csharp
try
{
    await NactiAsync();
}
catch (IOException ex)
{
    Console.WriteLine(ex.Message);
}
```

Pokud na `Task` nikdy nečekáme, výjimka v něm může zůstat bez povšimnutí.

## Výjimky při práci se soubory

Práce se soubory je jedním z míst, kde výjimky vznikají nejčastěji, protože soubor může chybět, být zamčený nebo se k němu nemusí mít uživatel právo. Nejčastější typy jsou `FileNotFoundException`, `DirectoryNotFoundException`, `UnauthorizedAccessException` a obecná `IOException`. V ukázce reagujeme na každou z nich zvlášť.

```csharp
try
{
    string text = File.ReadAllText("data.txt");
}
catch (FileNotFoundException)
{
    Console.WriteLine("Soubor neexistuje.");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("K souboru nemáte přístup.");
}
catch (IOException ex)
{
    Console.WriteLine($"Chyba při čtení: {ex.Message}");
}
```

Pořadí větví je důležité: obecná `IOException` je předkem `FileNotFoundException`, proto musí být až na konci.

## Shrnutí

Bloky `try` lze **vnořovat**, ale s mírou. Filtr **`when`** zúží zachycení výjimky podle podmínky. **`InnerException`** uchovává původní příčinu při vyvolání nové výjimky. Při opětovném vyhození používáme `throw;`, aby se zachoval zásobník volání. Výjimky patří k výjimečným situacím, pro běžné případy volíme návratové hodnoty a `TryParse`. K dobrým postupům patří zachytávání konkrétních typů, nepolykání výjimek a úklid pomocí `using` a `finally`. V asynchronních metodách se výjimka projeví až při `await`. Při práci se soubory se setkáme především s `FileNotFoundException`, `UnauthorizedAccessException` a `IOException`.
