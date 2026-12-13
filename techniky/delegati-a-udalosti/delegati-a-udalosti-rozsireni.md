# Delegáti a události - rozšíření

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](./) a není nezbytným minimem. Podíváme se na anonymní metody, zachycení proměnných, volbu mezi vlastním delegátem a typy `Action` a `Func`, vlastní argumenty událostí, bezpečné vyvolávání a správu odběratelů.

## Anonymní metody

**Anonymní metoda** je blok kódu bez názvu, který se přiřadí delegátu. Zapisuje se klíčovým slovem `delegate` a pochází ze starších verzí jazyka. Dnes ji ve většině případů nahrazuje stručnější lambda výraz, ale narazíme na ni ve starším kódu.

```csharp
Func<int, int> staraVerze = delegate (int x) { return x * 2; };
Func<int, int> novaVerze = x => x * 2;

Console.WriteLine(staraVerze(4));   // 8
Console.WriteLine(novaVerze(4));    // 8
```

Obě varianty dělají totéž, lambda je jen kratší.

## Zachycení proměnných (closures)

Lambda výraz nebo anonymní metoda může používat lokální proměnné okolní metody. Říkáme, že je **zachytí** (_closure_). Zachycená proměnná přitom nezaniká s koncem metody, dokud je delegát používán, a lambda vidí její **aktuální hodnotu**, nikoli kopii z okamžiku vytvoření.

```csharp
int pocitadlo = 0;
Action zvys = () => pocitadlo++;

zvys();
zvys();
Console.WriteLine(pocitadlo);   // 2, lambda změnila původní proměnnou
```

Je třeba dát pozor na zachycení proměnné cyklu `for`: všechny lambdy sdílejí tutéž proměnnou, a po skončení cyklu tedy vidí její konečnou hodnotu. U cyklu `foreach` se proměnná pro každý průchod vytváří znovu, takže se problém nevyskytuje.

```csharp
var akce = new List<Action>();
for (int i = 0; i < 3; i++)
{
    int kopie = i;                        // vlastní proměnná pro každý průchod
    akce.Add(() => Console.Write(kopie + " "));
}
akce.ForEach(a => a());   // 0 1 2 (bez kopie by se vypsalo 3 3 3)
```

## Vlastní delegáti versus Action a Func

V běžném kódu stačí `Action` a `Func`. Vlastní delegát se vyplatí tehdy, když chceme typu dát výstižný název, vyjádřit význam (například `delegate bool Validator(string text)`), použít `ref` či `out` parametry nebo když se delegát stane součástí veřejného rozhraní knihovny. Pro události je konvenčním delegátem `EventHandler`. Rozhodnutí nemá vliv na výkon, jde o čitelnost.

## Vlastní typy argumentů událostí

Pokud chceme s událostí předat další data, vytvoříme třídu odvozenou od `EventArgs`. Konvence doporučuje, aby jméno končilo na `EventArgs` a aby data byla jen pro čtení, protože s objektem pracují všichni odběratelé.

```csharp
class ObjednavkaEventArgs : EventArgs
{
    public int Cislo { get; }
    public decimal Castka { get; }

    public ObjednavkaEventArgs(int cislo, decimal castka)
    {
        Cislo = cislo;
        Castka = castka;
    }
}

class Eshop
{
    public event EventHandler<ObjednavkaEventArgs>? ObjednavkaPrijata;

    protected virtual void OnObjednavkaPrijata(ObjednavkaEventArgs e) =>
        ObjednavkaPrijata?.Invoke(this, e);

    public void Prijmi(int cislo, decimal castka) =>
        OnObjednavkaPrijata(new ObjednavkaEventArgs(cislo, castka));
}
```

Vyvolání události je zabaleno do chráněné virtuální metody `OnObjednavkaPrijata`, kterou může odvozená třída přepsat nebo využít. Jde o běžnou konvenci.

## Bezpečné vyvolávání událostí

Pokud událost nemá odběratele, je `null`, a proto ji vyvoláváme pomocí s ochranou (`if (event ≠ null) ...`) nebo `event?.Invoke(...)`. V programech s více vlákny by se však u varianty `if` mohl odběratel odhlásit mezi kontrolou a vyvoláním. Zápis `?.Invoke` je proti tomu bezpečný, protože si hodnotu delegáta před voláním zkopíruje do pomocné proměnné. Přesto je třeba pamatovat na dvě věci. Odběratelé se volají postupně a pokud jeden z nich vyvolá výjimku, další už se nezavolají. Pokud na tom záleží, můžeme projít odběratele jednotlivě metodou `GetInvocationList()` a výjimky zpracovat.

```csharp
foreach (EventHandler<ObjednavkaEventArgs> odberatel
    in ObjednavkaPrijata?.GetInvocationList() ?? Array.Empty<Delegate>())
{
    try { odberatel(this, e); }
    catch (Exception ex) { Console.WriteLine(ex.Message); }
}
```

Tento postup se používá jen tam, kde je odolnost vůči chybě odběratelů důležitá.

## Odhlášení odběratelů a správa životního cyklu

Vydavatel drží na své odběratele odkazy. Proto pokud se odběratel neodhlásí a vydavatel žije déle než on, **odběratel nemůže být uvolněn z paměti**, ačkoli jej už nepotřebujeme. Jde o typický zdroj úniků paměti (_memory leaks_). Odběratele je proto třeba odhlásit, když přestane být potřeba, například při zavření okna nebo v metodě `Dispose`.

```csharp
class Okno : IDisposable
{
    private readonly Teplomer teplomer;

    public Okno(Teplomer teplomer)
    {
        this.teplomer = teplomer;
        teplomer.TeplotaZmenena += Reaguj;      // přihlášení
    }

    private void Reaguj(double t) => Console.WriteLine(t);

    public void Dispose() => teplomer.TeplotaZmenena -= Reaguj;   // odhlášení
}
```

Odhlášení je možné jen u pojmenované metody, proto se pro dlouhodobé odběry anonymní lambdy nehodí.

## Slabé události (Weak Events)

**Slabá událost** (_weak event_) je vzor, ve kterém vydavatel drží na odběratele jen **slabý odkaz** (_weak reference_), který Garbage Collector nebere v úvahu, takže zapomenuté odhlášení nezpůsobí únik paměti. Platforma .NET nabízí podporu například ve WPF třídou `WeakEventManager`. Jde o specializované řešení pro dlouhodobé vydavatele s mnoha krátkodobými odběrateli, které potřebujeme zřídka. Zpravidla stačí důsledně odhlašovat.

## Shrnutí

**Anonymní metody** jsou starší zápis, který dnes nahrazují lambdy. Lambdy mohou **zachytávat proměnné** okolí a vidí jejich aktuální hodnotu, což je třeba mít na paměti zejména v cyklech. Vlastní delegáty používáme kvůli čitelnosti nebo speciálním parametrům, jinak stačí `Action` a `Func`. **Vlastní typy argumentů** odvozené od `EventArgs` přenášejí s událostí další data. Událost vyvoláváme bezpečně pomocí `?.Invoke` a u kritických míst chráníme každého odběratele samostatně. Odběratele je nutné **odhlašovat**, jinak vzniká riziko úniků paměti. **Slabé události** tento problém řeší slabými odkazy.
