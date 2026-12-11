# DateTime

Datum a čas se objevují téměř ve všech aplikacích: termíny, evidence docházky, logy, platnost dokladů nebo plánování událostí. Práce s nimi je přitom zrádnější, než se zdá, protože se v ní mísí kalendářní pravidla, různé formáty zápisu a jazyková nastavení. Platforma .NET proto nabízí vestavěnou strukturu **`DateTime`** pro bod v čase a **`TimeSpan`** pro časový interval. V této kapitole si ukážeme, jak hodnoty vytvářet, získat aktuální čas, porovnávat je a přičítat k nim intervaly. Potom se podíváme na formátování a parsování textu na datum a na vliv kultury.

## Datový typ DateTime

**`DateTime`** je struktura (hodnotový typ), která uchovává konkrétní okamžik jako datum a čas, a to s přesností na desetinu mikrosekundy (jeden „tik“, _tick_). Podporuje roky 1 až 9999. Struktura je neměnná: jakákoli úprava vytvoří novou hodnotu, stejně jako u řetězců. Jednotlivé části zjistíme pomocí vlastností `Year`, `Month`, `Day`, `Hour`, `Minute`, `Second` a `DayOfWeek`.

## Vytváření a inicializace hodnot DateTime

Konkrétní hodnotu vytvoříme konstruktorem, kterému předáme rok, měsíc, den a případně hodinu, minutu a sekundu. Neplatné datum, například 30. února, způsobí výjimku `ArgumentOutOfRangeException`. Pokud hodnotu nenastavíme, struktura obsahuje výchozí hodnotu `DateTime.MinValue`, tedy 1. 1. 0001.

```csharp
var datum = new DateTime(2025, 3, 14);                    // 14. 3. 2025, 00:00:00
var cas = new DateTime(2025, 3, 14, 9, 30, 0);            // 14. 3. 2025, 09:30:00

Console.WriteLine(cas.Year);          // 2025
Console.WriteLine(cas.DayOfWeek);     // Friday
Console.WriteLine(DateTime.IsLeapYear(2024));   // True, přestupný rok
Console.WriteLine(DateTime.DaysInMonth(2025, 2)); // 28
```

Pozor, měsíce se číslují od jedné, takže `3` je březen. Pomocné statické metody `IsLeapYear` a `DaysInMonth` pomáhají s kalendářními pravidly.

## Získávání aktuálního data a času

Aktuální okamžik vrací vlastnost `DateTime.Now` (místní čas) a `DateTime.UtcNow` (koordinovaný světový čas). Pouze dnešní datum bez času získáme z `DateTime.Today`. Pro měření doby trvání operace se `DateTime.Now` nehodí, protože není dostatečně přesný, a používá se `Stopwatch`.

```csharp
DateTime ted = DateTime.Now;
DateTime dnes = DateTime.Today;

Console.WriteLine(ted);              // např. 14.03.2025 9:30:12
Console.WriteLine(dnes);             // 14.03.2025 0:00:00
Console.WriteLine(ted.TimeOfDay);    // 09:30:12.1234567
```

Vlastnost `TimeOfDay` vrací část dne jako `TimeSpan`, vlastnost `Date` vrací datum bez času.

## Základní operace s datem a časem

### Porovnávání datumu a času

Datum a čas porovnáváme běžnými operátory `<`, `>`, `==` a `!=`. Dva časy jsou stejné, pokud se shodují všechny tiky, a proto se při porovnání kalendářních dnů používá vlastnost `Date`, která odstraní časovou složku.

```csharp
var a = new DateTime(2025, 3, 14, 9, 0, 0);
var b = new DateTime(2025, 3, 14, 17, 30, 0);

Console.WriteLine(a < b);                 // True
Console.WriteLine(a.Date == b.Date);      // True, stejný den
Console.WriteLine(a == b);                // False
```

První srovnání ukazuje, že `a` je dříve než `b`. Druhé porovnává pouze datum, a proto jsou obě hodnoty stejné.

### Přičítání a odečítání časových intervalů

Struktura `DateTime` je neměnná, takže přičítání vrací **novou** hodnotu. K dispozici jsou metody `AddDays`, `AddMonths`, `AddYears`, `AddHours`, `AddMinutes` a další, které přijímají i záporné hodnoty. Metoda `AddMonths` správně ošetřuje různou délku měsíců.

```csharp
var datum = new DateTime(2025, 1, 31);

Console.WriteLine(datum.AddDays(7));      // 7.2.2025
Console.WriteLine(datum.AddMonths(1));    // 28.2.2025, nejbližší platný den
Console.WriteLine(datum.AddYears(-1));    // 31.1.2024
```

Přičtení měsíce k 31. lednu nedává neexistující 31. únor, ale poslední den února. Pokud výsledek neuložíme do proměnné, volání nemá žádný efekt.

## Datový typ TimeSpan

**`TimeSpan`** představuje časový interval, tedy délku, a nikoli konkrétní okamžik. Vytvoříme jej konstruktorem nebo tovární metodou (`TimeSpan.FromHours(2)`) a lze jej získat odečtením dvou hodnot `DateTime`. Vlastnosti `Days`, `Hours`, `Minutes` udávají jednotlivé složky, zatímco `TotalDays`, `TotalHours`, `TotalMinutes` celkový interval vyjádřený v dané jednotce jako desetinné číslo.

```csharp
var zacatek = new DateTime(2025, 3, 14, 8, 0, 0);
var konec = new DateTime(2025, 3, 15, 10, 30, 0);

TimeSpan rozdil = konec - zacatek;
Console.WriteLine(rozdil);                  // 1.02:30:00
Console.WriteLine(rozdil.Hours);            // 2, pouze složka hodin
Console.WriteLine(rozdil.TotalHours);       // 26,5, celkový počet hodin

DateTime pozdeji = zacatek + TimeSpan.FromMinutes(90);   // 9:30
```

Rozdíl vznikl jako jeden den, dvě a půl hodiny. Častá chyba je zaměnit `Hours` (složku 0–23) a `TotalHours` (celkový počet hodin).

## Formátování data a času

Na text převádíme datum metodou `ToString` s formátovacím řetězcem nebo pomocí interpolace. Standardní formáty zadáváme jedním písmenem (`d` krátké datum, `D` dlouhé datum, `t` čas, `g` datum a čas), vlastní formáty skládáme ze zástupných znaků.

```csharp
var d = new DateTime(2025, 3, 14, 9, 5, 0);

Console.WriteLine(d.ToString("d"));                   // 14.03.2025
Console.WriteLine(d.ToString("dd.MM.yyyy HH:mm"));    // 14.03.2025 09:05
Console.WriteLine($"{d:yyyy-MM-dd}");                 // 2025-03-14
Console.WriteLine(d.ToString("D"));                   // pátek 14. března 2025
```

Důležitý je rozdíl mezi písmeny: `MM` je měsíc a `mm` minuty, `HH` hodiny ve 24hodinovém a `hh` ve 12hodinovém zápisu. Formát `yyyy-MM-dd` je mezinárodní a hodí se pro ukládání do souborů.

## Parsování textu na datum a čas

Opačný postup, převod textu na `DateTime`, provádí `DateTime.Parse` a bezpečnější `DateTime.TryParse`. Jejich chování závisí na kultuře a text, který neodpovídá formátu, způsobí neúspěch. U textu zadávaného uživatelem proto používáme `TryParse`.

```csharp
if (DateTime.TryParse("14.3.2025 9:30", out DateTime vysledek))
{
    Console.WriteLine(vysledek.Month);   // 3
}
else
{
    Console.WriteLine("Neplatné datum.");
}
```

Pokud je formát jasně určen, hodí se `ParseExact` s konkrétním vzorem. Té se věnuje rozšiřující část.

## Formátovací řetězce pro datum a čas

Nejčastější zástupné znaky vlastních formátů shrnuje následující tabulka.

| Zástupný znak | Význam            | Příklad |
| ------------- | ----------------- | ------- |
| `yyyy`        | rok (4 číslice)   | 2025    |
| `MM`          | měsíc (2 číslice) | 03      |
| `MMMM`        | název měsíce      | březen  |
| `dd`          | den v měsíci      | 14      |
| `dddd`        | název dne         | pátek   |
| `HH`          | hodiny (24h)      | 09      |
| `mm`          | minuty            | 05      |
| `ss`          | sekundy           | 00      |

Do formátu lze vložit i vlastní text uzavřený do apostrofů, například `"'Dnes je' dddd"`.

## CultureInfo a lokalizace data a času

Textový zápis data se liší podle země: v Česku `14. 3. 2025`, v USA `3/14/2025`, v ISO `2025-03-14`. Výchozí formát určuje **kultura** (`CultureInfo`). Pokud potřebujeme formát nezávislý na nastavení počítače, použijeme `CultureInfo.InvariantCulture`, případně zvolíme konkrétní kulturu.

```csharp
using System.Globalization;

var d = new DateTime(2025, 3, 14);
Console.WriteLine(d.ToString("D", new CultureInfo("cs-CZ")));   // pátek 14. března 2025
Console.WriteLine(d.ToString("D", new CultureInfo("en-US")));   // Friday, March 14, 2025
Console.WriteLine(d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
```

Pro uložení data do souboru nebo pro komunikaci mezi programy doporučujeme formát ISO `yyyy-MM-dd` s neutrální kulturou, aby jej mohl přečíst libovolný systém.

## Shrnutí

**`DateTime`** je neměnná struktura pro bod v čase, vytváříme ji konstruktorem a aktuální čas zjistíme pomocí `DateTime.Now`, `UtcNow` a `Today`. Hodnoty porovnáváme operátory a pro porovnání dnů používáme vlastnost `Date`. Přičítání zajišťují metody `AddDays`, `AddMonths`, `AddYears` a další, které vracejí novou hodnotu. **`TimeSpan`** představuje časový interval a vzniká odečtením dvou časů, přičemž je třeba rozlišovat složky (`Hours`) a celkové hodnoty (`TotalHours`). Text vytváříme metodou `ToString` s formátovacími řetězci a zpětně jej čteme metodami `Parse` a `TryParse`. Výsledek závisí na kultuře `CultureInfo`, pro neutrální formát používáme `InvariantCulture` a zápis ISO. Další témata, například `DateTimeKind`, `DateTimeOffset`, UTC a časová pásma, najdete v [rozšiřující části](datetime-rozsireni.md).
